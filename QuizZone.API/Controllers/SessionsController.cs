using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizZone.API.DTOs;
using QuizZone.API.Services;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SessionsController : ControllerBase
{
    private readonly SessionService _sessions;

    public SessionsController(SessionService sessions) => _sessions = sessions;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost("start")]
    public async Task<IActionResult> Start(StartSessionDto dto)
    {
        var session = await _sessions.StartAsync(UserId, dto.QuizId);
        if (session == null) return NotFound(new { message = "Quiz not found" });
        return Ok(session);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var session = await _sessions.GetSessionDtoAsync(id, UserId);
        if (session == null) return NotFound();
        return Ok(session);
    }

    [HttpPost("{id}/answer")]
    public async Task<IActionResult> SubmitAnswer(int id, SubmitAnswerDto dto)
    {
        var result = await _sessions.SubmitAnswerAsync(id, UserId, dto.AnswerId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMySessions() =>
        Ok(await _sessions.GetUserSessionsAsync(UserId));
}
