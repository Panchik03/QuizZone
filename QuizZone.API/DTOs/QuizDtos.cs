namespace QuizZone.API.DTOs;

public record CategoryDto(int Id, string Name, string TagClass, string BgColor, string TextColor);

public record QuizSummaryDto(
    int Id,
    string Title,
    CategoryDto Category,
    string Difficulty,
    int QuestionCount,
    int TimeLimitMinutes,
    int PlayCount
);

public record QuizDetailDto(
    int Id,
    string Title,
    CategoryDto Category,
    string Difficulty,
    int TimeLimitMinutes,
    int PlayCount,
    List<QuestionDto> Questions
);

public record QuestionDto(
    int Id,
    string Text,
    int OrderNumber,
    List<AnswerDto> Answers
);

public record AnswerDto(int Id, string Text);

public record CreateQuizDto(
    string Title,
    int CategoryId,
    string Difficulty,
    int TimeLimitMinutes,
    List<CreateQuestionDto> Questions
);

public record CreateQuestionDto(
    string Text,
    int OrderNumber,
    List<CreateAnswerDto> Answers
);

public record CreateAnswerDto(string Text, bool IsCorrect);
