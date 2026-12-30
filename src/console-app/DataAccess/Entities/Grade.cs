namespace console_app.DataAccess.Entities;

public class Grade
{
    public Grade(int id, int studentId, string topic, int score, DateOnly date)
    {
        Id = id;
        StudentId = studentId;
        Topic = topic;
        Score = score;
        Date = date;
    }

    public int Id { get; set; }
    public int StudentId { get; set; }
    public string Topic { get; set; }
    public int Score { get; set; }
    public DateOnly Date { get; set; }

    public Student Student { get; set; } = null!;
}