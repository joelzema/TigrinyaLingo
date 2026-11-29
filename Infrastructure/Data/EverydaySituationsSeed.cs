using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

internal static class EverydaySituationsSeed
{
    public static void Configure(ModelBuilder builder)
    {
        AddLesson(builder, 3001, 17, "Runt matbordet", [
            ("temye", "Jag är hungrig"), ("tsemi'e", "Jag är törstig"),
            ("tu'um eyu", "Det är gott"), ("tsegibe", "Jag är mätt")]);
        AddLesson(builder, 3002, 18, "På marknaden", [
            ("edaga abey alo?", "Var ligger marknaden?"), ("ezi edeli", "Jag vill ha den här"),
            ("kbur eyu", "Det är dyrt"), ("aydelyon", "Jag vill inte ha den")]);
        AddLesson(builder, 3003, 19, "Hitta rätt i stan", [
            ("tsegam", "Till vänster"), ("yeman", "Till höger"),
            ("bqetta", "Rakt fram"), ("rhuq dyu?", "Är det långt?")]);
        AddLesson(builder, 3004, 20, "När ska vi ses?", [
            ("tmali", "I går"), ("lomi", "I dag"),
            ("tsbah", "I morgon"), ("se'at kndey koynu?", "Vad är klockan?")]);
    }

    private static void AddLesson(ModelBuilder builder, int lessonId, int order, string title,
        (string Latin, string Meaning)[] expressions)
    {
        builder.Entity<Lesson>().HasData(new Lesson { Id = lessonId, CourseId = 1, Order = order, Title = title });
        for (var index = 0; index < expressions.Length; index++)
        {
            var questionId = 3001 + (lessonId - 3001) * 4 + index;
            builder.Entity<Question>().HasData(new Question {
                Id = questionId, LessonId = lessonId, LatinText = expressions[index].Latin,
                Audience = PhraseAudience.SameForBoth
            });
            for (var option = 0; option < expressions.Length; option++)
            {
                builder.Entity<Choice>().HasData(new Choice {
                    Id = 12001 + (questionId - 3001) * 4 + option, QuestionId = questionId,
                    Text = expressions[option].Meaning, IsCorrect = option == index
                });
            }
        }
    }
}
