namespace QuizZone.API.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string TagClass { get; set; } = string.Empty;
    public string BgColor { get; set; } = string.Empty;
    public string TextColor { get; set; } = string.Empty;

    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
