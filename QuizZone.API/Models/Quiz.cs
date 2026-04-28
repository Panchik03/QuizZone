namespace QuizZone.API.Models;

public enum Difficulty { Easy, Medium, Hard }

public class Quiz
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public Difficulty Difficulty { get; set; }
    public int TimeLimitMinutes { get; set; }
    public int PlayCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<QuizSession> Sessions { get; set; } = new List<QuizSession>();
}
