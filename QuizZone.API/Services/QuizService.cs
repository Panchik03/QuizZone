using Microsoft.EntityFrameworkCore;
using QuizZone.API.Data;
using QuizZone.API.DTOs;
using QuizZone.API.Models;

namespace QuizZone.API.Services;

public class QuizService
{
    private readonly AppDbContext _db;

    public QuizService(AppDbContext db) => _db = db;

    public async Task<List<QuizSummaryDto>> GetPopularAsync(int count = 6)
    {
        return await _db.Quizzes
            .Include(q => q.Category)
            .Include(q => q.Questions)
            .OrderByDescending(q => q.PlayCount)
            .Take(count)
            .Select(q => MapToSummary(q))
            .ToListAsync();
    }

    public async Task<List<QuizSummaryDto>> GetByCategoryAsync(int categoryId)
    {
        return await _db.Quizzes
            .Include(q => q.Category)
            .Include(q => q.Questions)
            .Where(q => q.CategoryId == categoryId)
            .OrderByDescending(q => q.PlayCount)
            .Select(q => MapToSummary(q))
            .ToListAsync();
    }

    public async Task<QuizDetailDto?> GetDetailAsync(int id)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Category)
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quiz == null) return null;

        return new QuizDetailDto(
            quiz.Id, quiz.Title,
            MapCategory(quiz.Category),
            quiz.Difficulty.ToString(),
            quiz.TimeLimitMinutes,
            quiz.PlayCount,
            quiz.Questions
                .OrderBy(q => q.OrderNumber)
                .Select(q => new QuestionDto(
                    q.Id, q.Text, q.OrderNumber,
                    q.Answers.Select(a => new AnswerDto(a.Id, a.Text)).ToList()
                )).ToList()
        );
    }

    public async Task<QuizSummaryDto?> CreateAsync(CreateQuizDto dto)
    {
        if (!Enum.TryParse<Difficulty>(dto.Difficulty, true, out var difficulty))
            return null;

        var quiz = new Quiz
        {
            Title = dto.Title,
            CategoryId = dto.CategoryId,
            Difficulty = difficulty,
            TimeLimitMinutes = dto.TimeLimitMinutes,
            Questions = dto.Questions.Select(q => new Question
            {
                Text = q.Text,
                OrderNumber = q.OrderNumber,
                Answers = q.Answers.Select(a => new Answer
                {
                    Text = a.Text,
                    IsCorrect = a.IsCorrect
                }).ToList()
            }).ToList()
        };
        _db.Quizzes.Add(quiz);
        await _db.SaveChangesAsync();
        await _db.Entry(quiz).Reference(q => q.Category).LoadAsync();

        return MapToSummary(quiz);
    }

    private static QuizSummaryDto MapToSummary(Quiz q) => new(
        q.Id, q.Title,
        MapCategory(q.Category),
        q.Difficulty.ToString(),
        q.Questions.Count,
        q.TimeLimitMinutes,
        q.PlayCount
    );

    private static CategoryDto MapCategory(Category c) =>
        new(c.Id, c.Name, c.TagClass, c.BgColor, c.TextColor);
}
