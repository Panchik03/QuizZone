namespace QuizZone.API.Models;

public class UserAnswer
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public QuizSession Session { get; set; } = null!;
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public int AnswerId { get; set; }
    public Answer Answer { get; set; } = null!;
    public bool IsCorrect { get; set; }
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
}
