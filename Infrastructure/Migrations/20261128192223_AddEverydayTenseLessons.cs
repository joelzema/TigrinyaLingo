using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEverydayTenseLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "Id", "CourseId", "Order", "Title" },
                values: new object[,]
                {
                    { 4001, 1, 24, "Dricka vatten – jag i tre tidsformer" },
                    { 4002, 1, 25, "Arbeta – jag i tre tidsformer" },
                    { 4003, 1, 26, "Laga mat – jag i tre tidsformer" },
                    { 4004, 1, 27, "Läsa en bok – jag i tre tidsformer" },
                    { 4005, 1, 28, "Köpa bröd – jag i tre tidsformer" },
                    { 4006, 1, 29, "Tala tigrinja – jag i tre tidsformer" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Audience", "AudioFileName", "LatinText", "LessonId", "TenseContext", "TenseGroup", "TenseNotes", "TenseReviewed", "Text", "TimeReference" },
                values: new object[,]
                {
                    { 4001, 4, null, "may yseti aleku", 4001, "Du har glaset vid munnen. Berätta vad du gör.", "Dricka vatten – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4002, 4, null, "may setye", 4001, "Glaset är tomt och någon frågar vad du drack till maten.", "Dricka vatten – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4003, 4, null, "may kseti eye", 4001, "Du har fyllt flaskan inför pausen. Berätta vad du ska dricka.", "Dricka vatten – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 4004, 4, null, "yserh aleku", 4002, "En vän ringer mitt under ditt arbetspass. Förklara vad du gör.", "Arbeta – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4005, 4, null, "serihe", 4002, "Ditt pass är slut. Berätta vad du gjorde tidigare.", "Arbeta – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4006, 4, null, "kserh eye", 4002, "Passet börjar efter lunch. Berätta vad du ska göra.", "Arbeta – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 4007, 4, null, "mgbi yserh aleku", 4003, "Du står vid spisen och rör om i grytan. Vad håller du på med?", "Laga mat – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4008, 4, null, "mgbi serihe", 4003, "Grytan står färdig på bordet. Berätta vad du gjorde före middagen.", "Laga mat – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4009, 4, null, "mgbi kserh eye", 4003, "Du har handlat men ännu inte börjat med middagen. Berätta om din plan.", "Laga mat – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 4010, 4, null, "mets'haf yenbib aleku", 4004, "Du är mitt i ett kapitel. Berätta vad du gör.", "Läsa en bok – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4011, 4, null, "mets'haf anbibe", 4004, "Du har läst ut boken. Vad gjorde du på tåget?", "Läsa en bok – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4012, 4, null, "mets'haf kenbib eye", 4004, "Du packar en bok till tågresan. Vad ska du göra ombord?", "Läsa en bok – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 4013, 4, null, "bani ygez'i aleku", 4005, "Du står i kassan på bageriet och betalar. Vad gör du?", "Köpa bröd – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4014, 4, null, "bani gezi'e", 4005, "Du kommer hem från bageriet med en påse. Berätta vad du gjorde.", "Köpa bröd – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4015, 4, null, "bani kgez'i eye", 4005, "Brödet hemma är slut. Berätta vad du ska göra på vägen hem.", "Köpa bröd – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 },
                    { 4016, 4, null, "tigrigna yzareb aleku", 4006, "Du är mitt i ett samtal. Berätta vilket språk du talar just nu.", "Tala tigrinja – jag", "Verbet står i jag-form även när ane inte sägs. Här används pågående nutid med aleku. Det är inte samma sak som att säga vad man brukar göra. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 1 },
                    { 4017, 4, null, "tigrigna tezaribe", 4006, "Språkcaféet är slut. Berätta vilket språk du talade där.", "Tala tigrinja – jag", "Verbet står i jag-form även när ane inte sägs. Här handlar det om en avslutad händelse. Samma form kan i ett annat sammanhang motsvara svenskans har gjort. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 2 },
                    { 4018, 4, null, "tigrigna kzareb eye", 4006, "Du är på väg till ett språkcafé. Berätta vilket språk du tänker tala.", "Tala tigrinja – jag", "Verbet står i jag-form även när ane inte sägs. Här används framtidsformen med k- och eye för något som ska hända senare. Källunderlag: The Essential Guide to Tigrinya (2019), tempusavsnitt och verblista. Egen lärargranskning återstår.", true, "", 3 }
                });

            migrationBuilder.InsertData(
                table: "Choices",
                columns: new[] { "Id", "IsCorrect", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 16001, true, 4001, "Jag dricker vatten just nu" },
                    { 16002, false, 4001, "Jag drack vatten" },
                    { 16003, false, 4001, "Jag ska dricka vatten" },
                    { 16004, false, 4001, "Jag arbetar just nu" },
                    { 16005, false, 4002, "Jag dricker vatten just nu" },
                    { 16006, true, 4002, "Jag drack vatten" },
                    { 16007, false, 4002, "Jag ska dricka vatten" },
                    { 16008, false, 4002, "Jag arbetade" },
                    { 16009, false, 4003, "Jag dricker vatten just nu" },
                    { 16010, false, 4003, "Jag drack vatten" },
                    { 16011, true, 4003, "Jag ska dricka vatten" },
                    { 16012, false, 4003, "Jag ska arbeta" },
                    { 16013, true, 4004, "Jag arbetar just nu" },
                    { 16014, false, 4004, "Jag arbetade" },
                    { 16015, false, 4004, "Jag ska arbeta" },
                    { 16016, false, 4004, "Jag lagar mat just nu" },
                    { 16017, false, 4005, "Jag arbetar just nu" },
                    { 16018, true, 4005, "Jag arbetade" },
                    { 16019, false, 4005, "Jag ska arbeta" },
                    { 16020, false, 4005, "Jag lagade mat" },
                    { 16021, false, 4006, "Jag arbetar just nu" },
                    { 16022, false, 4006, "Jag arbetade" },
                    { 16023, true, 4006, "Jag ska arbeta" },
                    { 16024, false, 4006, "Jag ska laga mat" },
                    { 16025, true, 4007, "Jag lagar mat just nu" },
                    { 16026, false, 4007, "Jag lagade mat" },
                    { 16027, false, 4007, "Jag ska laga mat" },
                    { 16028, false, 4007, "Jag läser en bok just nu" },
                    { 16029, false, 4008, "Jag lagar mat just nu" },
                    { 16030, true, 4008, "Jag lagade mat" },
                    { 16031, false, 4008, "Jag ska laga mat" },
                    { 16032, false, 4008, "Jag läste en bok" },
                    { 16033, false, 4009, "Jag lagar mat just nu" },
                    { 16034, false, 4009, "Jag lagade mat" },
                    { 16035, true, 4009, "Jag ska laga mat" },
                    { 16036, false, 4009, "Jag ska läsa en bok" },
                    { 16037, true, 4010, "Jag läser en bok just nu" },
                    { 16038, false, 4010, "Jag läste en bok" },
                    { 16039, false, 4010, "Jag ska läsa en bok" },
                    { 16040, false, 4010, "Jag köper bröd just nu" },
                    { 16041, false, 4011, "Jag läser en bok just nu" },
                    { 16042, true, 4011, "Jag läste en bok" },
                    { 16043, false, 4011, "Jag ska läsa en bok" },
                    { 16044, false, 4011, "Jag köpte bröd" },
                    { 16045, false, 4012, "Jag läser en bok just nu" },
                    { 16046, false, 4012, "Jag läste en bok" },
                    { 16047, true, 4012, "Jag ska läsa en bok" },
                    { 16048, false, 4012, "Jag ska köpa bröd" },
                    { 16049, true, 4013, "Jag köper bröd just nu" },
                    { 16050, false, 4013, "Jag köpte bröd" },
                    { 16051, false, 4013, "Jag ska köpa bröd" },
                    { 16052, false, 4013, "Jag talar tigrinja just nu" },
                    { 16053, false, 4014, "Jag köper bröd just nu" },
                    { 16054, true, 4014, "Jag köpte bröd" },
                    { 16055, false, 4014, "Jag ska köpa bröd" },
                    { 16056, false, 4014, "Jag talade tigrinja" },
                    { 16057, false, 4015, "Jag köper bröd just nu" },
                    { 16058, false, 4015, "Jag köpte bröd" },
                    { 16059, true, 4015, "Jag ska köpa bröd" },
                    { 16060, false, 4015, "Jag ska tala tigrinja" },
                    { 16061, true, 4016, "Jag talar tigrinja just nu" },
                    { 16062, false, 4016, "Jag talade tigrinja" },
                    { 16063, false, 4016, "Jag ska tala tigrinja" },
                    { 16064, false, 4016, "Jag dricker vatten just nu" },
                    { 16065, false, 4017, "Jag talar tigrinja just nu" },
                    { 16066, true, 4017, "Jag talade tigrinja" },
                    { 16067, false, 4017, "Jag ska tala tigrinja" },
                    { 16068, false, 4017, "Jag drack vatten" },
                    { 16069, false, 4018, "Jag talar tigrinja just nu" },
                    { 16070, false, 4018, "Jag talade tigrinja" },
                    { 16071, true, 4018, "Jag ska tala tigrinja" },
                    { 16072, false, 4018, "Jag ska dricka vatten" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16001);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16002);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16003);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16004);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16005);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16006);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16007);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16008);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16009);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16010);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16011);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16012);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16013);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16014);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16015);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16016);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16017);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16018);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16019);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16020);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16021);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16022);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16023);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16024);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16025);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16026);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16027);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16028);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16029);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16030);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16031);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16032);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16033);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16034);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16035);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16036);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16037);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16038);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16039);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16040);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16041);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16042);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16043);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16044);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16045);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16046);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16047);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16048);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16049);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16050);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16051);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16052);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16053);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16054);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16055);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16056);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16057);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16058);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16059);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16060);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16061);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16062);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16063);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16064);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16065);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16066);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16067);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16068);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16069);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16070);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16071);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 16072);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4001);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4002);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4003);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4004);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4005);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4006);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4007);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4008);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4009);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4010);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4011);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4012);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4013);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4014);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4015);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4016);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4017);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4018);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4001);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4002);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4003);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4004);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4005);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 4006);
        }
    }
}
