using console_app.DataAccess.Entities;

namespace console_app.DataAccess;


public static class SeedData
{
    public static List<Teacher> Teachers = new()
    {
        new(1, "Фаридун Каримов", 8,  "Душанбе"),
        new(2, "Нигора Саидова",  5,  "Худжанд"),
        new(3, "Рустам Назаров",  12, "Душанбе"),
        new(4, "Малика Юсупова",  3,  "Бохтар"),
    };

    public static List<Course> Courses = new()
    {
        new(1, "C# Основы",             1200, 64, 1),
        new(2, "ASP.NET Core",          1800, 80, 1),
        new(3, "SQL и PostgreSQL",      1000, 48, 3),
        new(4, "Frontend",              1100, 60, 2),
        new(5, "Python для начинающих", 900,  40, 4),
        new(6, "Docker и DevOps",       1500, 32, 3),
    };

    public static List<StudyGroup> Groups = new()
    {
        new(1, "CS-101",  1, new DateOnly(2026, 2, 1),  false),
        new(2, "CS-102",  1, new DateOnly(2026, 3, 15), true),
        new(3, "NET-201", 2, new DateOnly(2026, 4, 1),  false),
        new(4, "SQL-301", 3, new DateOnly(2026, 2, 10), false),
        new(5, "FE-401",  4, new DateOnly(2026, 3, 1),  true),
        new(6, "PY-501",  5, new DateOnly(2026, 5, 1),  true),
        new(7, "OPS-601", 6, new DateOnly(2026, 6, 1),  false),
        new(8, "FE-402",  4, new DateOnly(2026, 6, 15), false),
    };

    public static List<Student> Students = new()
    {
        new(1, "Али Рахимов", 19, "Душанбе", "+992901111111", 1),
        new(2, "Мадина Шарипова", 17, "Худжанд", null, 1),
        new(3, "Фарход Олимов", 22, "Душанбе", "+992902222222", 1),
        new(4, "Сара Назарова", 20, "Бохтар", "+992903333333", 2),
        new(5, "Карим Давлатов", 25, "Душанбе", null, 2),
        new(6, "Зарина Каримова", 18, "Куляб", "+992904444444", 3),
        new(7, "Бахтиёр Саидов", 23, "Душанбе", "+992905555555", 3),
        new(8, "Нилуфар Юсупова", 21, "Худжанд", "+992906666666", 3),
        new(9, "Шахзод Махмудов", 16, "Душанбе", null, 4),
        new(10, "Дилноза Холова", 24, "Бохтар", "+992907777777", 4),
        new(11, "Умед Шарипов", 27, "Душанбе", "+992908888888", 4),
        new(12, "Парвина Рустамова", 19, "Худжанд", null, 5),
        new(13, "Сухроб Ахмедов", 20, "Куляб", "+992909999999", 5),
        new(14, "Мехрона Азизова", 18, "Душанбе", "+992910000001", 5),
        new(15, "Джамшед Хакимов", 30, "Истаравшан", "+992910000002", 6),
        new(16, "Гулноза Мирзоева", 17, "Душанбе", null, 6),
        new(17, "Фирдавс Назаров", 22, "Бохтар", "+992910000003", 6),
        new(18, "Ситора Каримова", 21, "Душанбе", "+992910000004", 8),
        new(19, "Исмоил Расулов", 26, "Худжанд", null, 8),
        new(20, "Тахмина Шодиева", 19, "Душанбе", "+992910000005", 2),
    };

    public static List<Grade> Grades = new()
    {
        new(1, 1, "Тест 1", 85, new DateOnly(2026, 2, 20)),
        new(2, 1, "Тест 2", 90, new DateOnly(2026, 3, 10)),
        new(3, 1, "Проект", 78, new DateOnly(2026, 4, 5)),
        new(4, 2, "Тест 1", 72, new DateOnly(2026, 2, 20)),
        new(5, 2, "Тест 2", 65, new DateOnly(2026, 3, 10)),
        new(6, 3, "Тест 1", 55, new DateOnly(2026, 2, 20)),
        new(7, 3, "Тест 2", 70, new DateOnly(2026, 3, 10)),
        new(8, 3, "Проект", 88, new DateOnly(2026, 4, 5)),
        new(9, 4, "Тест 1", 92, new DateOnly(2026, 4, 1)),
        new(10, 4, "Проект", 95, new DateOnly(2026, 5, 10)),
        new(11, 5, "Тест 1", 48, new DateOnly(2026, 4, 1)),
        new(12, 5, "Тест 2", 58, new DateOnly(2026, 4, 20)),
        new(13, 6, "Тест 1", 81, new DateOnly(2026, 4, 25)),
        new(14, 6, "Тест 2", 77, new DateOnly(2026, 5, 15)),
        new(15, 6, "Проект", 84, new DateOnly(2026, 6, 1)),
        new(16, 7, "Тест 1", 100, new DateOnly(2026, 4, 25)),
        new(17, 7, "Тест 2", 94, new DateOnly(2026, 5, 15)),
        new(18, 8, "Тест 1", 67, new DateOnly(2026, 4, 25)),
        new(19, 8, "Проект", 73, new DateOnly(2026, 6, 1)),
        new(20, 9, "Тест 1", 59, new DateOnly(2026, 3, 1)),
        new(21, 9, "Тест 2", 62, new DateOnly(2026, 3, 20)),
        new(22, 10, "Тест 1", 88, new DateOnly(2026, 3, 1)),
        new(23, 10, "Тест 2", 91, new DateOnly(2026, 3, 20)),
        new(24, 10, "Проект", 86, new DateOnly(2026, 4, 15)),
        new(25, 11, "Тест 1", 75, new DateOnly(2026, 3, 1)),
        new(26, 12, "Тест 1", 80, new DateOnly(2026, 3, 25)),
        new(27, 12, "Тест 2", 69, new DateOnly(2026, 4, 10)),
        new(28, 13, "Тест 1", 52, new DateOnly(2026, 3, 25)),
        new(29, 13, "Тест 2", 61, new DateOnly(2026, 4, 10)),
        new(30, 14, "Тест 1", 97, new DateOnly(2026, 3, 25)),
        new(31, 14, "Проект", 93, new DateOnly(2026, 5, 1)),
        new(32, 15, "Тест 1", 70, new DateOnly(2026, 5, 20)),
        new(33, 15, "Тест 2", 74, new DateOnly(2026, 6, 5)),
        new(34, 16, "Тест 1", 45, new DateOnly(2026, 5, 20)),
        new(35, 17, "Тест 1", 83, new DateOnly(2026, 5, 20)),
        new(36, 17, "Тест 2", 79, new DateOnly(2026, 6, 5)),
        new(37, 17, "Проект", 90, new DateOnly(2026, 6, 25)),
        new(38, 18, "Тест 1", 66, new DateOnly(2026, 6, 30)),
    };
}
