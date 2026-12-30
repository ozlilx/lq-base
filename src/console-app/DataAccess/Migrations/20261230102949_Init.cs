using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace console_app.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261230102949_Init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Teachers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Experience = table.Column<int>(type: "integer", nullable: false),
                City = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Teachers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Title = table.Column<string>(type: "text", nullable: false),
                Price = table.Column<int>(type: "integer", nullable: false),
                Hours = table.Column<int>(type: "integer", nullable: false),
                TeacherId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Courses", x => x.Id);
                table.ForeignKey(
                    name: "FK_Courses_Teachers_TeacherId",
                    column: x => x.TeacherId,
                    principalTable: "Teachers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "StudyGroups",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                CourseId = table.Column<int>(type: "integer", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                IsOnline = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StudyGroups", x => x.Id);
                table.ForeignKey(
                    name: "FK_StudyGroups_Courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "Courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Age = table.Column<int>(type: "integer", nullable: false),
                City = table.Column<string>(type: "text", nullable: false),
                Phone = table.Column<string>(type: "text", nullable: true),
                GroupId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
                table.ForeignKey(
                    name: "FK_Students_StudyGroups_GroupId",
                    column: x => x.GroupId,
                    principalTable: "StudyGroups",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Grades",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                StudentId = table.Column<int>(type: "integer", nullable: false),
                Topic = table.Column<string>(type: "text", nullable: false),
                Score = table.Column<int>(type: "integer", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Grades", x => x.Id);
                table.ForeignKey(
                    name: "FK_Grades_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Teachers",
            columns: new[] { "Id", "City", "Experience", "Name" },
            values: new object[,]
            {
                { 1, "Душанбе", 8, "Фаридун Каримов" },
                { 2, "Худжанд", 5, "Нигора Саидова" },
                { 3, "Душанбе", 12, "Рустам Назаров" },
                { 4, "Бохтар", 3, "Малика Юсупова" }
            });

        migrationBuilder.InsertData(
            table: "Courses",
            columns: new[] { "Id", "Hours", "Price", "TeacherId", "Title" },
            values: new object[,]
            {
                { 1, 64, 1200, 1, "C# Основы" },
                { 2, 80, 1800, 1, "ASP.NET Core" },
                { 3, 48, 1000, 3, "SQL и PostgreSQL" },
                { 4, 60, 1100, 2, "Frontend" },
                { 5, 40, 900, 4, "Python для начинающих" },
                { 6, 32, 1500, 3, "Docker и DevOps" }
            });

        migrationBuilder.InsertData(
            table: "StudyGroups",
            columns: new[] { "Id", "CourseId", "IsOnline", "Name", "StartDate" },
            values: new object[,]
            {
                { 1, 1, false, "CS-101", new DateOnly(2026, 2, 1) },
                { 2, 1, true, "CS-102", new DateOnly(2026, 3, 15) },
                { 3, 2, false, "NET-201", new DateOnly(2026, 4, 1) },
                { 4, 3, false, "SQL-301", new DateOnly(2026, 2, 10) },
                { 5, 4, true, "FE-401", new DateOnly(2026, 3, 1) },
                { 6, 5, true, "PY-501", new DateOnly(2026, 5, 1) },
                { 7, 6, false, "OPS-601", new DateOnly(2026, 6, 1) },
                { 8, 4, false, "FE-402", new DateOnly(2026, 6, 15) }
            });

        migrationBuilder.InsertData(
            table: "Students",
            columns: new[] { "Id", "Age", "City", "GroupId", "Name", "Phone" },
            values: new object[,]
            {
                { 1, 19, "Душанбе", 1, "Али Рахимов", "+992901111111" },
                { 2, 17, "Худжанд", 1, "Мадина Шарипова", null },
                { 3, 22, "Душанбе", 1, "Фарход Олимов", "+992902222222" },
                { 4, 20, "Бохтар", 2, "Сара Назарова", "+992903333333" },
                { 5, 25, "Душанбе", 2, "Карим Давлатов", null },
                { 6, 18, "Куляб", 3, "Зарина Каримова", "+992904444444" },
                { 7, 23, "Душанбе", 3, "Бахтиёр Саидов", "+992905555555" },
                { 8, 21, "Худжанд", 3, "Нилуфар Юсупова", "+992906666666" },
                { 9, 16, "Душанбе", 4, "Шахзод Махмудов", null },
                { 10, 24, "Бохтар", 4, "Дилноза Холова", "+992907777777" },
                { 11, 27, "Душанбе", 4, "Умед Шарипов", "+992908888888" },
                { 12, 19, "Худжанд", 5, "Парвина Рустамова", null },
                { 13, 20, "Куляб", 5, "Сухроб Ахмедов", "+992909999999" },
                { 14, 18, "Душанбе", 5, "Мехрона Азизова", "+992910000001" },
                { 15, 30, "Истаравшан", 6, "Джамшед Хакимов", "+992910000002" },
                { 16, 17, "Душанбе", 6, "Гулноза Мирзоева", null },
                { 17, 22, "Бохтар", 6, "Фирдавс Назаров", "+992910000003" },
                { 18, 21, "Душанбе", 8, "Ситора Каримова", "+992910000004" },
                { 19, 26, "Худжанд", 8, "Исмоил Расулов", null },
                { 20, 19, "Душанбе", 2, "Тахмина Шодиева", "+992910000005" }
            });

        migrationBuilder.InsertData(
            table: "Grades",
            columns: new[] { "Id", "Date", "Score", "StudentId", "Topic" },
            values: new object[,]
            {
                { 1, new DateOnly(2026, 2, 20), 85, 1, "Тест 1" },
                { 2, new DateOnly(2026, 3, 10), 90, 1, "Тест 2" },
                { 3, new DateOnly(2026, 4, 5), 78, 1, "Проект" },
                { 4, new DateOnly(2026, 2, 20), 72, 2, "Тест 1" },
                { 5, new DateOnly(2026, 3, 10), 65, 2, "Тест 2" },
                { 6, new DateOnly(2026, 2, 20), 55, 3, "Тест 1" },
                { 7, new DateOnly(2026, 3, 10), 70, 3, "Тест 2" },
                { 8, new DateOnly(2026, 4, 5), 88, 3, "Проект" },
                { 9, new DateOnly(2026, 4, 1), 92, 4, "Тест 1" },
                { 10, new DateOnly(2026, 5, 10), 95, 4, "Проект" },
                { 11, new DateOnly(2026, 4, 1), 48, 5, "Тест 1" },
                { 12, new DateOnly(2026, 4, 20), 58, 5, "Тест 2" },
                { 13, new DateOnly(2026, 4, 25), 81, 6, "Тест 1" },
                { 14, new DateOnly(2026, 5, 15), 77, 6, "Тест 2" },
                { 15, new DateOnly(2026, 6, 1), 84, 6, "Проект" },
                { 16, new DateOnly(2026, 4, 25), 100, 7, "Тест 1" },
                { 17, new DateOnly(2026, 5, 15), 94, 7, "Тест 2" },
                { 18, new DateOnly(2026, 4, 25), 67, 8, "Тест 1" },
                { 19, new DateOnly(2026, 6, 1), 73, 8, "Проект" },
                { 20, new DateOnly(2026, 3, 1), 59, 9, "Тест 1" },
                { 21, new DateOnly(2026, 3, 20), 62, 9, "Тест 2" },
                { 22, new DateOnly(2026, 3, 1), 88, 10, "Тест 1" },
                { 23, new DateOnly(2026, 3, 20), 91, 10, "Тест 2" },
                { 24, new DateOnly(2026, 4, 15), 86, 10, "Проект" },
                { 25, new DateOnly(2026, 3, 1), 75, 11, "Тест 1" },
                { 26, new DateOnly(2026, 3, 25), 80, 12, "Тест 1" },
                { 27, new DateOnly(2026, 4, 10), 69, 12, "Тест 2" },
                { 28, new DateOnly(2026, 3, 25), 52, 13, "Тест 1" },
                { 29, new DateOnly(2026, 4, 10), 61, 13, "Тест 2" },
                { 30, new DateOnly(2026, 3, 25), 97, 14, "Тест 1" },
                { 31, new DateOnly(2026, 5, 1), 93, 14, "Проект" },
                { 32, new DateOnly(2026, 5, 20), 70, 15, "Тест 1" },
                { 33, new DateOnly(2026, 6, 5), 74, 15, "Тест 2" },
                { 34, new DateOnly(2026, 5, 20), 45, 16, "Тест 1" },
                { 35, new DateOnly(2026, 5, 20), 83, 17, "Тест 1" },
                { 36, new DateOnly(2026, 6, 5), 79, 17, "Тест 2" },
                { 37, new DateOnly(2026, 6, 25), 90, 17, "Проект" },
                { 38, new DateOnly(2026, 6, 30), 66, 18, "Тест 1" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Courses_TeacherId",
            table: "Courses",
            column: "TeacherId");

        migrationBuilder.CreateIndex(
            name: "IX_Grades_StudentId",
            table: "Grades",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_Students_GroupId",
            table: "Students",
            column: "GroupId");

        migrationBuilder.CreateIndex(
            name: "IX_StudyGroups_CourseId",
            table: "StudyGroups",
            column: "CourseId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Grades");

        migrationBuilder.DropTable(
            name: "Students");

        migrationBuilder.DropTable(
            name: "StudyGroups");

        migrationBuilder.DropTable(
            name: "Courses");

        migrationBuilder.DropTable(
            name: "Teachers");
    }
}
