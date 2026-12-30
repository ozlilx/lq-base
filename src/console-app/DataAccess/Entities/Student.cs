namespace console_app.DataAccess.Entities;

public class Student
{
    public Student(int id, string name, int age, string city, string? phone, int groupId)
    {
        Id = id;
        Name = name;
        Age = age;
        City = city;
        Phone = phone;
        GroupId = groupId;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
    public string? Phone { get; set; }
    public int GroupId { get; set; }

    public StudyGroup Group { get; set; } = null!;
    public List<Grade> Grades { get; set; } = new();
}