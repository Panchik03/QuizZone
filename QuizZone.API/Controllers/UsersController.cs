using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizZone.API.Data;
using QuizZone.API.DTOs;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;

    public UsersController(AppDbContext db) => _db = db;

    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var accuracy = user.TotalAnswered > 0
            ? Math.Round((double)user.TotalCorrect / user.TotalAnswered * 100, 1)
            : 0;

        return Ok(new UserProfileDto(
            user.Id, user.Username, user.Email,
            user.TotalScore, user.QuizzesTaken, accuracy
        ));
    }

    [HttpGet("me/stats")]
    public async Task<IActionResult> GetMyStats()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var accuracy = user.TotalAnswered > 0
            ? Math.Round((double)user.TotalCorrect / user.TotalAnswered * 100, 1)
            : 0;

        return Ok(new UserStatsDto(
            user.TotalScore, user.QuizzesTaken,
            user.TotalCorrect, user.TotalAnswered, accuracy
        ));
    }
}
