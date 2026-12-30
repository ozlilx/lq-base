using System.Globalization;
using System.Text;
using console_app.DataAccess;
using console_app.DataAccess.Entities;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using AppDbContext dbContext = new AppDbContext();


Console.WriteLine("=== Задача 1 ===");
IQueryable<string> dushanbeNames = dbContext.Students
    .Where(s => s.City == "Душанбе")
    .OrderBy(s => s.Id)
    .Select(s => s.Name);
foreach (string name in dushanbeNames)
    Console.WriteLine(name);

Console.WriteLine("=== Задача 2 ===");
IQueryable<Student> olderThan22 = dbContext.Students
    .Where(s => s.Age > 22)
    .OrderBy(s => s.Id);
foreach (Student s in olderThan22)
    Console.WriteLine($"{s.Name} — {s.Age}");

Console.WriteLine("=== Задача 3 ===");
IQueryable<string> expensiveCourses = dbContext.Courses
    .Where(c => c.Price > 1000)
    .OrderBy(c => c.Id)
    .Select(c => c.Title);
foreach (string title in expensiveCourses)
    Console.WriteLine(title);

Console.WriteLine("=== Задача 4 ===");
IQueryable<Student> withoutPhone = dbContext.Students
    .Where(s => s.Phone == null)
    .OrderBy(s => s.Id);
foreach (Student s in withoutPhone)
    Console.WriteLine(s.Name);

Console.WriteLine("=== Задача 5 ===");
IQueryable<StudyGroup> onlineGroups = dbContext.StudyGroups
    .Where(g => g.IsOnline)
    .OrderBy(g => g.Id);
foreach (StudyGroup g in onlineGroups)
    Console.WriteLine($"{g.Name} — {g.StartDate:dd.MM.yyyy}");

Console.WriteLine("=== Задача 6 ===");
IEnumerable<string> numberedTeachers = dbContext.Teachers
    .OrderBy(t => t.Id)
    .AsEnumerable()
    .Select((t, i) => $"{i + 1}. {t.Name}");
foreach (string line in numberedTeachers)
    Console.WriteLine(line);

Console.WriteLine("=== Задача 7 ===");
IQueryable<Student> startsWithS = dbContext.Students
    .Where(s => s.Name.StartsWith("С"))
    .OrderBy(s => s.Id);
foreach (Student s in startsWithS)
    Console.WriteLine(s.Name);

Console.WriteLine("=== Задача 8 ===");
var pricePerHour = dbContext.Courses
    .OrderBy(c => c.Id)
    .Select(c => new { c.Title, PerHour = (double)c.Price / c.Hours });
foreach (var c in pricePerHour)
    Console.WriteLine($"{c.Title}: {c.PerHour:F1} сомони/час");


Console.WriteLine("=== Задача 9 ===");
IQueryable<Student> youngest = dbContext.Students
    .OrderBy(s => s.Age)
    .ThenBy(s => s.Id) 
    .Take(5);
foreach (Student s in youngest)
    Console.WriteLine($"{s.Name} — {s.Age}");

Console.WriteLine("=== Задача 10 ===");
IQueryable<Course> coursesByPrice = dbContext.Courses
    .OrderByDescending(c => c.Price);
foreach (Course c in coursesByPrice)
    Console.WriteLine($"{c.Title} — {c.Price}");

Console.WriteLine("=== Задача 11 ===");
IQueryable<Student> byCityAndName = dbContext.Students
    .Where(s => s.Age >= 22)
    .OrderBy(s => s.City)
    .ThenBy(s => s.Name);
foreach (Student s in byCityAndName)
    Console.WriteLine($"{s.City} — {s.Name} — {s.Age}");

Console.WriteLine("=== Задача 12 ===");
int page = 3;
int size = 5;
IQueryable<Student> studentsPage = dbContext.Students
    .OrderBy(s => s.Id)
    .Skip((page - 1) * size)
    .Take(size);
foreach (Student s in studentsPage)
    Console.WriteLine($"{s.Id}. {s.Name}");

Console.WriteLine("=== Задача 13 ===");
IQueryable<Grade> studentGrades = dbContext.Grades
    .Where(g => g.StudentId == 3)
    .OrderByDescending(g => g.Score);
foreach (Grade g in studentGrades)
    Console.WriteLine($"{g.Topic}: {g.Score}");

Console.WriteLine("=== Задача 14 ===");
IQueryable<string> teachersByExperience = dbContext.Teachers
    .OrderByDescending(t => t.Experience)
    .Select(t => $"{t.Name} ({t.Experience})");
Console.WriteLine(string.Join(", ", teachersByExperience));


Console.WriteLine("=== Задача 15 ===");
Student firstFromBokhtar = dbContext.Students
    .OrderBy(s => s.Id)
    .First(s => s.City == "Бохтар");
Console.WriteLine($"{firstFromBokhtar.Name}, {firstFromBokhtar.Age}");

Console.WriteLine("=== Задача 16 ===");
Student? olderThan40 = dbContext.Students
    .OrderBy(s => s.Id)
    .FirstOrDefault(s => s.Age > 40);
Console.WriteLine(olderThan40?.Name ?? "Не найден");

Console.WriteLine("=== Задача 17 ===");
Console.WriteLine(dbContext.Courses.Single(c => c.Id == 4).Title);
Console.WriteLine(dbContext.Students.Single(s => s.City == "Истаравшан").Name);

Console.WriteLine("=== Задача 18 ===");

try
{
    dbContext.Students.Single(s => s.City == "Куляб");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    dbContext.Students.Single(s => s.City == "Пенджикент");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("=== Задача 19 ===");
StudyGroup lastGroup = dbContext.StudyGroups
    .OrderBy(g => g.StartDate)
    .Last();
Console.WriteLine($"{lastGroup.Name} — {lastGroup.StartDate:dd.MM.yyyy}");
Student fifthStudent = dbContext.Students
    .OrderBy(s => s.Id)
    .ElementAt(4);
Console.WriteLine(fifthStudent.Name);


Console.WriteLine("=== Задача 20 ===");
Console.WriteLine(dbContext.Students.Any(s => s.Age < 17));
Console.WriteLine(dbContext.Students.Any(s => s.City == "Истаравшан" && s.Phone == null));

Console.WriteLine("=== Задача 21 ===");
Console.WriteLine(dbContext.Courses.All(c => c.Price >= 900));
Console.WriteLine(dbContext.Courses.All(c => c.Hours >= 40));

Console.WriteLine("=== Задача 22 ===");
IQueryable<string> studentCities = dbContext.Students.Select(s => s.City);
Console.WriteLine(studentCities.Contains("Куляб"));
Console.WriteLine(studentCities.Contains("Пенджикент"));

Console.WriteLine("=== Задача 23 ===");

IQueryable<string> groupsWithStudents = dbContext.StudyGroups
    .OrderBy(g => g.Id)
    .Select(g => g.Name + ": " + (g.Students.Any() ? "есть студенты" : "пусто"));
foreach (string line in groupsWithStudents)
    Console.WriteLine(line);



Console.WriteLine("=== Задача 24 ===");
Console.WriteLine(dbContext.Students.Count(s => s.City == "Душанбе"));
Console.WriteLine(dbContext.Students.Count(s => s.Age < 18));

Console.WriteLine("=== Задача 25 ===");
Console.WriteLine(dbContext.Courses.Sum(c => c.Price));
Console.WriteLine(dbContext.Courses.Sum(c => c.Hours));

Console.WriteLine("=== Задача 26 ===");
Console.WriteLine($"{dbContext.Students.Average(s => s.Age):F1}");

Console.WriteLine("=== Задача 27 ===");
int minScore = dbContext.Grades.Min(g => g.Score);
int maxScore = dbContext.Grades.Max(g => g.Score);
Console.WriteLine($"Минимум: {minScore}, максимум: {maxScore}");

Console.WriteLine("=== Задача 28 ===");
Student oldest = dbContext.Students.MaxBy(s => s.Age)!;
Student youngestStudent = dbContext.Students.MinBy(s => s.Age)!;
Console.WriteLine($"Старший: {oldest.Name} ({oldest.Age})");
Console.WriteLine($"Младший: {youngestStudent.Name} ({youngestStudent.Age})");

Console.WriteLine("=== Задача 29 ===");
double averageScore = dbContext.Grades
    .Where(g => g.StudentId == 1)
    .Average(g => g.Score);
Console.WriteLine($"{averageScore:F1}");

Console.WriteLine("=== Задача 30 ===");
Console.WriteLine(dbContext.Grades.Count(g => g.Score < 60));
