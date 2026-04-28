namespace QuizZone.API.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int QuizzesTaken { get; set; }
    public int TotalCorrect { get; set; }
    public int TotalAnswered { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<QuizSession> Sessions { get; set; } = new List<QuizSession>();
}
