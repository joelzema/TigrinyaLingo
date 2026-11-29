using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using TigrinyaLingo.Models;

namespace TigrinyaLingo.Services;

// Förkunskaper styr rekommendationer. Alla färdiga lektionsquiz är öppna.
public class LearningPathService(ApplicationDbContext context)
{
    private static bool IsReady(Question question, int choices, int correct) =>
        choices == 4 && correct == 1 && TenseGuide.IsPublished(question)
        && (!string.IsNullOrWhiteSpace(question.AudioFileName) || !string.IsNullOrWhiteSpace(question.LatinText));

    internal static bool IsReady(Lesson lesson) => lesson.Questions.Count > 0
        && lesson.Questions.All(q => IsReady(q, q.Choices.Count, q.Choices.Count(c => c.IsCorrect)));

    public async Task<List<CourseDetailsViewModel>> CoursesAsync(string? userId, int? courseId = null)
    {
        var courseQuery = context.Courses.AsNoTracking();
        var questionQuery = context.Questions.AsNoTracking();
        if (courseId.HasValue)
        {
            courseQuery = courseQuery.Where(c => c.Id == courseId.Value);
            questionQuery = questionQuery.Where(q => q.Lesson!.CourseId == courseId.Value);
        }

        var courses = await courseQuery.OrderBy(c => c.Title).ThenBy(c => c.Id)
            .Select(c => new CourseDetailsViewModel {
                Id = c.Id, Title = c.Title, Description = c.Description,
                Lessons = c.Lessons.OrderBy(l => l.Order).ThenBy(l => l.Id)
                    .Select(l => new LessonListItemViewModel { Id = l.Id, Order = l.Order, Title = l.Title }).ToList()
            }).ToListAsync();

        // Samma publiceringskontroll som i quizet. Översikten behöver bara antal alternativ, aldrig svarstexterna.
        var questions = await questionQuery.Select(q => new {
            q.LessonId,
            Word = new Question { LatinText = q.LatinText, AudioFileName = q.AudioFileName,
                TimeReference = q.TimeReference, TenseGroup = q.TenseGroup, TenseContext = q.TenseContext,
                TenseNotes = q.TenseNotes, TenseReviewed = q.TenseReviewed },
            Choices = q.Choices.Count(), Correct = q.Choices.Count(choice => choice.IsCorrect)
        }).ToListAsync();
        var words = questions.ToLookup(q => q.LessonId);

        var lessons = courses.SelectMany(course => course.Lessons).ToDictionary(lesson => lesson.Id);
        foreach (var lesson in lessons.Values)
        {
            var items = words[lesson.Id];
            lesson.WordCount = items.Count();
            lesson.IsReady = lesson.WordCount > 0 && items.All(q => IsReady(q.Word, q.Choices, q.Correct));
        }

        if (userId is not null)
        {
            var progress = await context.UserProgresses.AsNoTracking()
                .Where(p => p.UserId == userId && (!courseId.HasValue || p.Lesson!.CourseId == courseId.Value))
                .Select(p => new { p.LessonId, p.Score, p.CompletedAt }).ToListAsync();
            foreach (var saved in progress)
            {
                if (!lessons.TryGetValue(saved.LessonId, out var lesson)) continue;
                lesson.BestScore = saved.Score;
                lesson.IsCompleted = saved.CompletedAt.HasValue;
            }
            var introductory = courses.SingleOrDefault(c => c.Id == 1);
            if (introductory is not null)
            {
                var experience = await context.UserLearningPreferences.Where(p => p.UserId == userId)
                    .Select(p => (LearningExperience?)p.Experience).SingleOrDefaultAsync();
                introductory.RecommendedStartingOrder = LearningPreferenceService.StartingOrder(experience);
            }
        }
        return courses;
    }
}
