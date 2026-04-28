namespace QuizZone.API.DTOs;

public record LeaderboardEntryDto(
    int Rank,
    int UserId,
    string Username,
    int TotalScore,
    int QuizzesTaken,
    bool IsCurrentUser
);

public record GlobalStatsDto(
    int TotalQuizzes,
    int TotalUsers,
    int TotalSessions
);
