namespace console_app.DataAccess.Entities;

public class Teacher
{
    public Teacher(int id, string name, int experience, string city)
    {
        Id = id;
        Name = name;
        Experience = experience;
        City = city;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public int Experience { get; set; }
    public string City { get; set; }

    public List<Course> Courses { get; set; } = new();
}