using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEverydaySituations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Lessons",
                columns: new[] { "Id", "CourseId", "Order", "Title" },
                values: new object[,]
                {
                    { 3001, 1, 20, "Runt matbordet" },
                    { 3002, 1, 21, "På marknaden" },
                    { 3003, 1, 22, "Hitta rätt i stan" },
                    { 3004, 1, 23, "När ska vi ses?" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "Audience", "AudioFileName", "LatinText", "LessonId", "TenseContext", "TenseGroup", "TenseNotes", "TenseReviewed", "Text", "TimeReference" },
                values: new object[,]
                {
                    { 3001, 4, null, "temye", 3001, null, null, null, false, "", 0 },
                    { 3002, 4, null, "tsemi'e", 3001, null, null, null, false, "", 0 },
                    { 3003, 4, null, "tu'um eyu", 3001, null, null, null, false, "", 0 },
                    { 3004, 4, null, "tsegibe", 3001, null, null, null, false, "", 0 },
                    { 3005, 4, null, "edaga abey alo?", 3002, null, null, null, false, "", 0 },
                    { 3006, 4, null, "ezi edeli", 3002, null, null, null, false, "", 0 },
                    { 3007, 4, null, "kbur eyu", 3002, null, null, null, false, "", 0 },
                    { 3008, 4, null, "aydelyon", 3002, null, null, null, false, "", 0 },
                    { 3009, 4, null, "tsegam", 3003, null, null, null, false, "", 0 },
                    { 3010, 4, null, "yeman", 3003, null, null, null, false, "", 0 },
                    { 3011, 4, null, "bqetta", 3003, null, null, null, false, "", 0 },
                    { 3012, 4, null, "rhuq dyu?", 3003, null, null, null, false, "", 0 },
                    { 3013, 4, null, "tmali", 3004, null, null, null, false, "", 0 },
                    { 3014, 4, null, "lomi", 3004, null, null, null, false, "", 0 },
                    { 3015, 4, null, "tsbah", 3004, null, null, null, false, "", 0 },
                    { 3016, 4, null, "se'at kndey koynu?", 3004, null, null, null, false, "", 0 }
                });

            migrationBuilder.InsertData(
                table: "Choices",
                columns: new[] { "Id", "IsCorrect", "QuestionId", "Text" },
                values: new object[,]
                {
                    { 12001, true, 3001, "Jag är hungrig" },
                    { 12002, false, 3001, "Jag är törstig" },
                    { 12003, false, 3001, "Det är gott" },
                    { 12004, false, 3001, "Jag är mätt" },
                    { 12005, false, 3002, "Jag är hungrig" },
                    { 12006, true, 3002, "Jag är törstig" },
                    { 12007, false, 3002, "Det är gott" },
                    { 12008, false, 3002, "Jag är mätt" },
                    { 12009, false, 3003, "Jag är hungrig" },
                    { 12010, false, 3003, "Jag är törstig" },
                    { 12011, true, 3003, "Det är gott" },
                    { 12012, false, 3003, "Jag är mätt" },
                    { 12013, false, 3004, "Jag är hungrig" },
                    { 12014, false, 3004, "Jag är törstig" },
                    { 12015, false, 3004, "Det är gott" },
                    { 12016, true, 3004, "Jag är mätt" },
                    { 12017, true, 3005, "Var ligger marknaden?" },
                    { 12018, false, 3005, "Jag vill ha den här" },
                    { 12019, false, 3005, "Det är dyrt" },
                    { 12020, false, 3005, "Jag vill inte ha den" },
                    { 12021, false, 3006, "Var ligger marknaden?" },
                    { 12022, true, 3006, "Jag vill ha den här" },
                    { 12023, false, 3006, "Det är dyrt" },
                    { 12024, false, 3006, "Jag vill inte ha den" },
                    { 12025, false, 3007, "Var ligger marknaden?" },
                    { 12026, false, 3007, "Jag vill ha den här" },
                    { 12027, true, 3007, "Det är dyrt" },
                    { 12028, false, 3007, "Jag vill inte ha den" },
                    { 12029, false, 3008, "Var ligger marknaden?" },
                    { 12030, false, 3008, "Jag vill ha den här" },
                    { 12031, false, 3008, "Det är dyrt" },
                    { 12032, true, 3008, "Jag vill inte ha den" },
                    { 12033, true, 3009, "Till vänster" },
                    { 12034, false, 3009, "Till höger" },
                    { 12035, false, 3009, "Rakt fram" },
                    { 12036, false, 3009, "Är det långt?" },
                    { 12037, false, 3010, "Till vänster" },
                    { 12038, true, 3010, "Till höger" },
                    { 12039, false, 3010, "Rakt fram" },
                    { 12040, false, 3010, "Är det långt?" },
                    { 12041, false, 3011, "Till vänster" },
                    { 12042, false, 3011, "Till höger" },
                    { 12043, true, 3011, "Rakt fram" },
                    { 12044, false, 3011, "Är det långt?" },
                    { 12045, false, 3012, "Till vänster" },
                    { 12046, false, 3012, "Till höger" },
                    { 12047, false, 3012, "Rakt fram" },
                    { 12048, true, 3012, "Är det långt?" },
                    { 12049, true, 3013, "I går" },
                    { 12050, false, 3013, "I dag" },
                    { 12051, false, 3013, "I morgon" },
                    { 12052, false, 3013, "Vad är klockan?" },
                    { 12053, false, 3014, "I går" },
                    { 12054, true, 3014, "I dag" },
                    { 12055, false, 3014, "I morgon" },
                    { 12056, false, 3014, "Vad är klockan?" },
                    { 12057, false, 3015, "I går" },
                    { 12058, false, 3015, "I dag" },
                    { 12059, true, 3015, "I morgon" },
                    { 12060, false, 3015, "Vad är klockan?" },
                    { 12061, false, 3016, "I går" },
                    { 12062, false, 3016, "I dag" },
                    { 12063, false, 3016, "I morgon" },
                    { 12064, true, 3016, "Vad är klockan?" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12001);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12002);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12003);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12004);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12005);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12006);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12007);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12008);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12009);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12010);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12011);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12012);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12013);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12014);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12015);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12016);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12017);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12018);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12019);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12020);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12021);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12022);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12023);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12024);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12025);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12026);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12027);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12028);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12029);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12030);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12031);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12032);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12033);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12034);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12035);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12036);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12037);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12038);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12039);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12040);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12041);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12042);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12043);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12044);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12045);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12046);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12047);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12048);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12049);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12050);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12051);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12052);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12053);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12054);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12055);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12056);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12057);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12058);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12059);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12060);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12061);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12062);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12063);

            migrationBuilder.DeleteData(
                table: "Choices",
                keyColumn: "Id",
                keyValue: 12064);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3001);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3002);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3003);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3004);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3005);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3006);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3007);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3008);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3009);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3010);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3011);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3012);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3013);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3014);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3015);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3016);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 3001);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 3002);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 3003);

            migrationBuilder.DeleteData(
                table: "Lessons",
                keyColumn: "Id",
                keyValue: 3004);
        }
    }
}
