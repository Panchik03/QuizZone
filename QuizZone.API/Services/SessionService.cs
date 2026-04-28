using Microsoft.EntityFrameworkCore;
using QuizZone.API.Data;
using QuizZone.API.DTOs;
using QuizZone.API.Models;

namespace QuizZone.API.Services;

public class SessionService
{
    private readonly AppDbContext _db;

    public SessionService(AppDbContext db) => _db = db;

    public async Task<SessionDto?> StartAsync(int userId, int quizId)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz == null) return null;

        var existing = await _db.Sessions
            .Where(s => s.UserId == userId && s.QuizId == quizId && s.Status == SessionStatus.InProgress)
            .ToListAsync();
        existing.ForEach(s => s.Status = SessionStatus.Abandoned);

        var session = new QuizSession { UserId = userId, QuizId = quizId };
        _db.Sessions.Add(session);
        quiz.PlayCount++;
        await _db.SaveChangesAsync();

        return await GetSessionDtoAsync(session.Id, userId);
    }

    public async Task<SessionDto?> GetSessionDtoAsync(int sessionId, int userId)
    {
        var session = await _db.Sessions
            .Include(s => s.Quiz).ThenInclude(q => q.Questions).ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null) return null;

        var questions = session.Quiz.Questions.OrderBy(q => q.OrderNumber).ToList();
        CurrentQuestionDto? current = null;

        if (session.Status == SessionStatus.InProgress && session.CurrentQuestionIndex < questions.Count)
        {
            var q = questions[session.CurrentQuestionIndex];
            current = new CurrentQuestionDto(
                q.Id, q.Text,
                session.CurrentQuestionIndex + 1,
                questions.Count,
                q.Answers.Select(a => new AnswerDto(a.Id, a.Text)).ToList()
            );
        }

        return new SessionDto(
            session.Id, session.QuizId, session.Quiz.Title,
            session.Status.ToString(),
            session.CurrentQuestionIndex,
            questions.Count,
            session.Score,
            session.StartedAt,
            current
        );
    }

    public async Task<AnswerResultDto?> SubmitAnswerAsync(int sessionId, int userId, int answerId)
    {
        var session = await _db.Sessions
            .Include(s => s.Quiz).ThenInclude(q => q.Questions).ThenInclude(q => q.Answers)
            .Include(s => s.UserAnswers)
            .FirstOrDefaultAsync(s => s.Id == sessionId && s.UserId == userId);

        if (session == null || session.Status != SessionStatus.InProgress) return null;

        var questions = session.Quiz.Questions.OrderBy(q => q.OrderNumber).ToList();
        if (session.CurrentQuestionIndex >= questions.Count) return null;

        var currentQuestion = questions[session.CurrentQuestionIndex];
        var selectedAnswer = currentQuestion.Answers.FirstOrDefault(a => a.Id == answerId);
        if (selectedAnswer == null) return null;

        var correctAnswer = currentQuestion.Answers.First(a => a.IsCorrect);
        var isCorrect = selectedAnswer.IsCorrect;

        session.UserAnswers.Add(new UserAnswer
        {
            SessionId = sessionId,
            QuestionId = currentQuestion.Id,
            AnswerId = answerId,
            IsCorrect = isCorrect
        });

        if (isCorrect) session.Score += 10;
        session.CurrentQuestionIndex++;

        bool isCompleted = session.CurrentQuestionIndex >= questions.Count;
        SessionSummaryDto? summary = null;

        if (isCompleted)
        {
            session.Status = SessionStatus.Completed;
            session.CompletedAt = DateTime.UtcNow;

            var user = await _db.Users.FindAsync(userId);
            if (user != null)
            {
                user.TotalScore += session.Score;
                user.QuizzesTaken++;
                user.TotalAnswered += questions.Count;
                user.TotalCorrect += session.UserAnswers.Count(a => a.IsCorrect);
            }

            summary = new SessionSummaryDto(
                session.Score,
                questions.Count,
                Math.Round((double)session.UserAnswers.Count(a => a.IsCorrect) / questions.Count * 100, 1),
                session.CompletedAt!.Value - session.StartedAt
            );
        }

        await _db.SaveChangesAsync();

        return new AnswerResultDto(isCorrect, correctAnswer.Id, session.Score, isCompleted, summary);
    }

    public async Task<List<SessionDto>> GetUserSessionsAsync(int userId)
    {
        var sessions = await _db.Sessions
            .Include(s => s.Quiz)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartedAt)
            .ToListAsync();

        var result = new List<SessionDto>();
        foreach (var s in sessions)
        {
            var dto = await GetSessionDtoAsync(s.Id, userId);
            if (dto != null) result.Add(dto);
        }
        return result;
    }
}
