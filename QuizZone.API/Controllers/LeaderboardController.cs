using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizZone.API.Data;
using QuizZone.API.DTOs;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaderboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public LeaderboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int top = 10)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var users = await _db.Users
            .OrderByDescending(u => u.TotalScore)
            .Take(top)
            .ToListAsync();

        var entries = users.Select((u, i) => new LeaderboardEntryDto(
            i + 1, u.Id, u.Username, u.TotalScore, u.QuizzesTaken,
            currentUserId != null && u.Id == int.Parse(currentUserId)
        )).ToList();

        return Ok(entries);
    }
}
