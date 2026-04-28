namespace QuizZone.API.DTOs;

public record UserProfileDto(
    int Id,
    string Username,
    string Email,
    int TotalScore,
    int QuizzesTaken,
    double AvgAccuracy
);

public record UserStatsDto(
    int TotalScore,
    int QuizzesTaken,
    int TotalCorrect,
    int TotalAnswered,
    double AvgAccuracy
);
