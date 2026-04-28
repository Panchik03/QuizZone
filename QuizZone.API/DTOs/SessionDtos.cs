namespace QuizZone.API.DTOs;

public record StartSessionDto(int QuizId);

public record SessionDto(
    int Id,
    int QuizId,
    string QuizTitle,
    string Status,
    int CurrentQuestionIndex,
    int TotalQuestions,
    int Score,
    DateTime StartedAt,
    CurrentQuestionDto? CurrentQuestion
);

public record CurrentQuestionDto(
    int Id,
    string Text,
    int QuestionNumber,
    int TotalQuestions,
    List<AnswerDto> Answers
);

public record SubmitAnswerDto(int AnswerId);

public record AnswerResultDto(
    bool IsCorrect,
    int CorrectAnswerId,
    int CurrentScore,
    bool IsCompleted,
    SessionSummaryDto? Summary
);

public record SessionSummaryDto(
    int Score,
    int TotalQuestions,
    double Accuracy,
    TimeSpan Duration
);
