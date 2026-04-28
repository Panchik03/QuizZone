namespace QuizZone.API.Models;

public enum SessionStatus { InProgress, Completed, Abandoned }

public class QuizSession
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public SessionStatus Status { get; set; } = SessionStatus.InProgress;
    public int CurrentQuestionIndex { get; set; }
    public int Score { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
