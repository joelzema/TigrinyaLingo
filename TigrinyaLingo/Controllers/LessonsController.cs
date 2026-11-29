using Infrastructure.Data;
using System.Security.Claims;
using TigrinyaLingo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TigrinyaLingo.Models;

namespace TigrinyaLingo.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class LessonsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly LearningPreferenceService _preferences;
        public LessonsController(ApplicationDbContext context, LearningPreferenceService preferences) { _context = context; _preferences = preferences; }

        public async Task<IActionResult> Details(int id)
        {
            // Alla färdiga lektionsquiz är öppna. Fråga om startpunkt första gången.
            // Besökare kan fortfarande läsa ord utan konto.
            if (User.Identity?.IsAuthenticated == true)
            {
                var session = await _context.Lessons.AsNoTracking()
                    .Include(lesson => lesson.Questions).ThenInclude(question => question.Choices)
                    .SingleOrDefaultAsync(lesson => lesson.Id == id);
                if (session is null) return NotFound();
                if (await _preferences.FindAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!) is null)
                    return RedirectToAction("Index", "LearningPreferences", new { returnUrl = Url.Action("Details", "Lessons", new { id }) });
                return View("~/Views/Quiz/Index.cshtml", QuizController.BuildQuiz(session));
            }
            var source = await _context.Lessons.AsNoTracking()
                .Include(lesson => lesson.Course)
                .Include(lesson => lesson.Questions).ThenInclude(question => question.Choices)
                .SingleOrDefaultAsync(lesson => lesson.Id == id);
            if (source is null) return NotFound();
            var lesson = new LessonDetailsViewModel
            {
                Id = source.Id, Title = source.Title, CourseId = source.CourseId, CourseTitle = source.Course!.Title,
                Words = TenseGuide.InStudyOrder(source.Questions.Where(TenseGuide.IsPublished))
                    .Select(question => new StudyWordViewModel
                    {
                        LatinText = question.LatinText, Audience = question.Audience, AudioFileName = question.AudioFileName,
                        TenseHint = TenseGuide.For(question),
                        Meaning = question.Choices.Where(choice => choice.IsCorrect).OrderBy(choice => choice.Id)
                            .Select(choice => choice.Text).FirstOrDefault() ?? "Översättning saknas"
                    }).ToList()
            };
            return View(lesson);
        }
    }
}
