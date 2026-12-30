namespace console_app.DataAccess.Entities;

public class Course
{
    public Course(int id, string title, int price, int hours, int teacherId)
    {
        Id = id;
        Title = title;
        Price = price;
        Hours = hours;
        TeacherId = teacherId;
    }

    public int Id { get; set; }
    public string Title { get; set; }
    public int Price { get; set; }
    public int Hours { get; set; }
    public int TeacherId { get; set; }

    public Teacher Teacher { get; set; } = null!;
    public List<StudyGroup> Groups { get; set; } = new();
}