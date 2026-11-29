using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRoutineTenseLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "Id", "CourseId", "Order", "Title" },
                values: new object[,]
                {
                    { 5001, 1, 30, "Tvätta kläder – jag i tre tidsformer" },
                    { 5002, 1, 31, "Öppna en dörr – jag i tre tidsformer" },
                    { 5003, 1, 32, "Stänga en dörr – jag i tre tidsformer" },
                    { 5004, 1, 33, "Vänta – jag i tre tidsformer" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Audience", "AudioFileName", "LatinText", "LessonId", "TenseContext", "TenseGroup", "TenseNotes", "TenseReviewed", "Text", "TimeReference" },
                values: new object[,]
                {
                    { 5001, 4, null, "kdan yhatsb aleku", 5001, "Du står med händerna i tvättbaljan och gnuggar en skjorta. Vad gör du?", "Tvätta kläder – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 5002, 4, null, "kdan hatsibe", 5001, "Kläderna hänger på tork. Vad gjorde du i morse?", "Tvätta kläder – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 5003, 4, null, "kdan khatsb eye", 5001, "Tvättkorgen är full. Vad ska du göra efter frukost?", "Tvätta kläder – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 5004, 4, null, "ma'tso ykheft aleku", 5002, "Din vän står utanför. Du trycker ner handtaget och drar dörren mot dig. Vad gör du?", "Öppna en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 5005, 4, null, "ma'tso kefite", 5002, "Din vän har kommit in. Vad gjorde du för att släppa in henne?", "Öppna en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 5006, 4, null, "ma'tso kkheft eye", 5002, "Det ringer på. Du sitter kvar vid bordet. Vad ska du göra för att släppa in din vän?", "Öppna en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 5007, 4, null, "ma'tso y'atsu aleku", 5003, "Du drar igen dörren. Medan den rör sig frågar din vän vad du gör.", "Stänga en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 5008, 4, null, "ma'tso 'atsiye", 5003, "Nu är dörren stängd och det har slutat dra. Vad gjorde du?", "Stänga en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 5009, 4, null, "ma'tso k'atsu eye", 5003, "Det drar från hallen. Dörren står öppen och du är på väg dit. Vad ska du göra?", "Stänga en dörr – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 5010, 4, null, "ytsbe aleku", 5004, "Du står vid hållplatsen och bussen har ännu inte kommit. Vad gör du?", "Vänta – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 5011, 4, null, "tetsebiye", 5004, "Nu sitter du på bussen. Vad gjorde du vid hållplatsen innan du steg på?", "Vänta – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 5012, 4, null, "ktsbe eye", 5004, "Du är på väg till hållplatsen. Vad ska du göra där tills bussen kommer?", "Vänta – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 }
                });

            migrationBuilder.InsertData(
                table: "Choices",
                columns: new[] { "Id", "IsCorrect", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 20001, true, 5001, "Jag tvättar kläder just nu" },
                    { 20002, false, 5001, "Jag tvättade kläder" },
                    { 20003, false, 5001, "Jag ska tvätta kläder" },
                    { 20004, false, 5001, "Jag öppnar en dörr just nu" },
                    { 20005, false, 5002, "Jag tvättar kläder just nu" },
                    { 20006, true, 5002, "Jag tvättade kläder" },
                    { 20007, false, 5002, "Jag ska tvätta kläder" },
                    { 20008, false, 5002, "Jag öppnade en dörr" },
                    { 20009, false, 5003, "Jag tvättar kläder just nu" },
                    { 20010, false, 5003, "Jag tvättade kläder" },
                    { 20011, true, 5003, "Jag ska tvätta kläder" },
                    { 20012, false, 5003, "Jag ska öppna en dörr" },
                    { 20013, true, 5004, "Jag öppnar en dörr just nu" },
                    { 20014, false, 5004, "Jag öppnade en dörr" },
                    { 20015, false, 5004, "Jag ska öppna en dörr" },
                    { 20016, false, 5004, "Jag stänger en dörr just nu" },
                    { 20017, false, 5005, "Jag öppnar en dörr just nu" },
                    { 20018, true, 5005, "Jag öppnade en dörr" },
                    { 20019, false, 5005, "Jag ska öppna en dörr" },
                    { 20020, false, 5005, "Jag stängde en dörr" },
                    { 20021, false, 5006, "Jag öppnar en dörr just nu" },
                    { 20022, false, 5006, "Jag öppnade en dörr" },
                    { 20023, true, 5006, "Jag ska öppna en dörr" },
                    { 20024, false, 5006, "Jag ska stänga en dörr" },
                    { 20025, true, 5007, "Jag stänger en dörr just nu" },
                    { 20026, false, 5007, "Jag stängde en dörr" },
                    { 20027, false, 5007, "Jag ska stänga en dörr" },
                    { 20028, false, 5007, "Jag väntar just nu" },
                    { 20029, false, 5008, "Jag stänger en dörr just nu" },
                    { 20030, true, 5008, "Jag stängde en dörr" },
                    { 20031, false, 5008, "Jag ska stänga en dörr" },
                    { 20032, false, 5008, "Jag väntade" },
                    { 20033, false, 5009, "Jag stänger en dörr just nu" },
                    { 20034, false, 5009, "Jag stängde en dörr" },
                    { 20035, true, 5009, "Jag ska stänga en dörr" },
                    { 20036, false, 5009, "Jag ska vänta" },
                    { 20037, true, 5010, "Jag väntar just nu" },
                    { 20038, false, 5010, "Jag väntade" },
                    { 20039, false, 5010, "Jag ska vänta" },
                    { 20040, false, 5010, "Jag tvättar kläder just nu" },
                    { 20041, false, 5011, "Jag väntar just nu" },
                    { 20042, true, 5011, "Jag väntade" },
                    { 20043, false, 5011, "Jag ska vänta" },
                    { 20044, false, 5011, "Jag tvättade kläder" },
                    { 20045, false, 5012, "Jag väntar just nu" },
                    { 20046, false, 5012, "Jag väntade" },
                    { 20047, true, 5012, "Jag ska vänta" },
                    { 20048, false, 5012, "Jag ska tvätta kläder" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20001);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20002);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20003);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20004);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20005);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20006);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20007);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20008);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20009);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20010);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20011);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20012);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20013);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20014);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20015);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20016);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20017);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20018);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20019);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20020);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20021);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20022);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20023);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20024);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20025);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20026);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20027);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20028);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20029);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20030);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20031);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20032);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20033);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20034);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20035);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20036);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20037);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20038);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20039);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20040);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20041);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20042);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20043);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20044);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20045);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20046);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20047);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 20048);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5001);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5002);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5003);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5004);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5005);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5006);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5007);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5008);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5009);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5010);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5011);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5012);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 5001);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 5002);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 5003);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 5004);
        }
    }
}
