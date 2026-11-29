using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

// Endast nya innehålls-ID:n. Språkunderlag och avgränsningar: LEARNING_CONTENT_SOURCES.md.
internal static class TenseLearningSeedData
{
    public static void Configure(ModelBuilder builder)
    {
        var verbs = new[] {
            (Order: 21, Title: "Äta – jag", Forms: new[] { "ane ybel'e aleku", "ane beli'e", "ane kbel'e eye" },
                Meanings: new[] { "Jag äter just nu", "Jag åt", "Jag ska äta" },
                Contexts: new[] { "Du sitter med maten och äter just nu. Berätta vad du håller på med.", "Måltiden är avslutad. Berätta att du åt tidigare.", "Du har inte börjat äta. Berätta att du ska äta senare." }),
            (Order: 25, Title: "Gå – jag", Forms: new[] { "ane ykeyd aleku", "ane keyde", "ane kkeyd eye" },
                Meanings: new[] { "Jag är på väg", "Jag gick", "Jag ska gå" },
                Contexts: new[] { "Du har gett dig av och är på väg just nu. Berätta det.", "Besöket är över. Berätta att du gick dit tidigare.", "Du är fortfarande hemma. Berätta att du ska gå senare." }),
            (Order: 32, Title: "Prata – jag", Forms: new[] { "ane yzareb aleku", "ane tezaribe", "ane kzareb eye" },
                Meanings: new[] { "Jag pratar just nu", "Jag pratade", "Jag ska prata" },
                Contexts: new[] { "Samtalet pågår och du pratar just nu. Berätta vad du håller på med.", "Samtalet är avslutat. Berätta att du pratade tidigare.", "Samtalet har inte börjat. Berätta att du ska prata senare." })
        };
        AddLessons(builder, verbs, 2001, 2001, 8001);
        var everydayVerbs = new[] {
            (Order: 22, Title: "Dricka vatten – jag", Forms: new[] { "may yseti aleku", "may setye", "may kseti eye" },
                Meanings: new[] { "Jag dricker vatten just nu", "Jag drack vatten", "Jag ska dricka vatten" },
                Contexts: new[] { "Du har glaset vid munnen. Berätta vad du gör.", "Glaset är tomt och någon frågar vad du drack till maten.", "Du har fyllt flaskan inför pausen. Berätta vad du ska dricka." }),
            (Order: 30, Title: "Arbeta – jag", Forms: new[] { "yserh aleku", "serihe", "kserh eye" },
                Meanings: new[] { "Jag arbetar just nu", "Jag arbetade", "Jag ska arbeta" },
                Contexts: new[] { "En vän ringer mitt under ditt arbetspass. Förklara vad du gör.", "Ditt pass är slut. Berätta vad du gjorde tidigare.", "Passet börjar efter lunch. Berätta vad du ska göra." }),
            (Order: 24, Title: "Laga mat – jag", Forms: new[] { "mgbi yserh aleku", "mgbi serihe", "mgbi kserh eye" },
                Meanings: new[] { "Jag lagar mat just nu", "Jag lagade mat", "Jag ska laga mat" },
                Contexts: new[] { "Du står vid spisen och rör om i grytan. Vad håller du på med?", "Grytan står färdig på bordet. Berätta vad du gjorde före middagen.", "Du har handlat men ännu inte börjat med middagen. Berätta om din plan." }),
            (Order: 31, Title: "Läsa en bok – jag", Forms: new[] { "mets'haf yenbib aleku", "mets'haf anbibe", "mets'haf kenbib eye" },
                Meanings: new[] { "Jag läser en bok just nu", "Jag läste en bok", "Jag ska läsa en bok" },
                Contexts: new[] { "Du är mitt i ett kapitel. Berätta vad du gör.", "Du har läst ut boken. Vad gjorde du på tåget?", "Du packar en bok till tågresan. Vad ska du göra ombord?" }),
            (Order: 23, Title: "Köpa bröd – jag", Forms: new[] { "bani ygez'i aleku", "bani gezi'e", "bani kgez'i eye" },
                Meanings: new[] { "Jag köper bröd just nu", "Jag köpte bröd", "Jag ska köpa bröd" },
                Contexts: new[] { "Du står i kassan på bageriet och betalar. Vad gör du?", "Du kommer hem från bageriet med en påse. Berätta vad du gjorde.", "Brödet hemma är slut. Berätta vad du ska göra på vägen hem." }),
            (Order: 33, Title: "Tala tigrinja – jag", Forms: new[] { "tigrigna yzareb aleku", "tigrigna tezaribe", "tigrigna kzareb eye" },
                Meanings: new[] { "Jag talar tigrinja just nu", "Jag talade tigrinja", "Jag ska tala tigrinja" },
                Contexts: new[] { "Du är mitt i ett samtal. Berätta vilket språk du talar just nu.", "Språkcaféet är slut. Berätta vilket språk du talade där.", "Du är på väg till ett språkcafé. Berätta vilket språk du tänker tala." })
        };
        AddLessons(builder, everydayVerbs, 4001, 4001, 16001);
        var routineVerbs = new[] {
            (Order: 29, Title: "Tvätta kläder – jag", Forms: new[] { "kdan yhatsb aleku", "kdan hatsibe", "kdan khatsb eye" },
                Meanings: new[] { "Jag tvättar kläder just nu", "Jag tvättade kläder", "Jag ska tvätta kläder" },
                Contexts: new[] { "Du står med händerna i tvättbaljan och gnuggar en skjorta. Vad gör du?", "Kläderna hänger på tork. Vad gjorde du i morse?", "Tvättkorgen är full. Vad ska du göra efter frukost?" }),
            (Order: 27, Title: "Öppna en dörr – jag", Forms: new[] { "ma'tso ykheft aleku", "ma'tso kefite", "ma'tso kkheft eye" },
                Meanings: new[] { "Jag öppnar en dörr just nu", "Jag öppnade en dörr", "Jag ska öppna en dörr" },
                Contexts: new[] { "Din vän står utanför. Du trycker ner handtaget och drar dörren mot dig. Vad gör du?", "Din vän har kommit in. Vad gjorde du för att släppa in henne?", "Det ringer på. Du sitter kvar vid bordet. Vad ska du göra för att släppa in din vän?" }),
            (Order: 28, Title: "Stänga en dörr – jag", Forms: new[] { "ma'tso y'atsu aleku", "ma'tso 'atsiye", "ma'tso k'atsu eye" },
                Meanings: new[] { "Jag stänger en dörr just nu", "Jag stängde en dörr", "Jag ska stänga en dörr" },
                Contexts: new[] { "Du drar igen dörren. Medan den rör sig frågar din vän vad du gör.", "Nu är dörren stängd och det har slutat dra. Vad gjorde du?", "Det drar från hallen. Dörren står öppen och du är på väg dit. Vad ska du göra?" }),
            (Order: 26, Title: "Vänta – jag", Forms: new[] { "ytsbe aleku", "tetsebiye", "ktsbe eye" },
                Meanings: new[] { "Jag väntar just nu", "Jag väntade", "Jag ska vänta" },
                Contexts: new[] { "Du står vid hållplatsen och bussen har ännu inte kommit. Vad gör du?", "Nu sitter du på bussen. Vad gjorde du vid hållplatsen innan du steg på?", "Du är på väg till hållplatsen. Vad ska du göra där tills bussen kommer?" })
        };
        AddLessons(builder, routineVerbs, 5001, 5001, 20001);
    }

    private static void AddLessons(ModelBuilder builder, (int Order, string Title, string[] Forms, string[] Meanings, string[] Contexts)[] verbs,
        int firstLessonId, int firstQuestionId, int firstChoiceId)
    {
        for (var verb = 0; verb < verbs.Length; verb++)
        {
            var item = verbs[verb];
            var lessonId = firstLessonId + verb;
            builder.Entity<Lesson>().HasData(new Lesson { Id = lessonId, CourseId = 1, Order = item.Order, Title = item.Title + " i tre tidsformer" });
            for (var time = 0; time < 3; time++)
            {
                var id = firstQuestionId + verb * 3 + time;
                var note = firstLessonId == 2001 ? "Ane betyder jag. Formen används oavsett talarens kön. " : "Verbet står i jag-form även när ane inte sägs. ";
                note += time switch {
                    0 => "Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra.",
                    1 => "Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort.",
                    _ => "Här används framtidsformen med k- och eye för något som ska hända senare."
                };
                if (lessonId == 2002) note += " Gå betyder här att bege sig eller förflytta sig; formen säger inte i sig att man går till fots.";
                note += " Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.";
                builder.Entity<Question>().HasData(new Question { Id = id, LessonId = lessonId,
                    LatinText = item.Forms[time], Audience = PhraseAudience.SameForBoth,
                    TenseGroup = item.Title, TimeReference = (TimeReference)(time + 1),
                    TenseContext = item.Contexts[time], TenseNotes = note, TenseReviewed = true });
                var meanings = item.Meanings.Append(verbs[(verb + 1) % verbs.Length].Meanings[time]).ToArray();
                for (var option = 0; option < 4; option++)
                    builder.Entity<Choice>().HasData(new Choice { Id = firstChoiceId + (id - firstQuestionId) * 4 + option,
                        QuestionId = id, Text = meanings[option], IsCorrect = option == time });
            }
        }
    }
}
