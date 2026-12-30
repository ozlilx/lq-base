namespace console_app.DataAccess.Entities;

public class StudyGroup
{
    public StudyGroup(int id, string name, int courseId, DateOnly startDate, bool isOnline)
    {
        Id = id;
        Name = name;
        CourseId = courseId;
        StartDate = startDate;
        IsOnline = isOnline;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public int CourseId { get; set; }
    public DateOnly StartDate { get; set; }
    public bool IsOnline { get; set; }

    public Course Course { get; set; } = null!;
    public List<Student> Students { get; set; } = new();
}