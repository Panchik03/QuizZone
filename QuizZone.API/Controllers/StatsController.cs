using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizZone.API.Data;
using QuizZone.API.DTOs;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatsController : ControllerBase
{
    private readonly AppDbContext _db;

    public StatsController(AppDbContext db) => _db = db;

    /// <summary>
    /// Returns the 4 stats shown in the homepage stats row:
    /// totalQuizzes, yourScore, quizzesTaken, avgAccuracy
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var totalQuizzes = await _db.Quizzes.CountAsync();
        var totalUsers   = await _db.Users.CountAsync();
        var totalSessions= await _db.Sessions.CountAsync();

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        object? userStats = null;

        if (userIdClaim != null)
        {
            var userId = int.Parse(userIdClaim);
            var user = await _db.Users.FindAsync(userId);
            if (user != null)
            {
                var accuracy = user.TotalAnswered > 0
                    ? Math.Round((double)user.TotalCorrect / user.TotalAnswered * 100, 1)
                    : 0;

                userStats = new
                {
                    yourScore    = user.TotalScore,
                    quizzesTaken = user.QuizzesTaken,
                    avgAccuracy  = accuracy
                };
            }
        }

        return Ok(new
        {
            totalQuizzes,
            totalUsers,
            totalSessions,
            user = userStats
        });
    }
}
