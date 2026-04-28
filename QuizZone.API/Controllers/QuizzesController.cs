using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizZone.API.DTOs;
using QuizZone.API.Services;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly QuizService _quizService;

    public QuizzesController(QuizService quizService) => _quizService = quizService;

    [HttpGet("popular")]
    public async Task<IActionResult> GetPopular([FromQuery] int count = 6) =>
        Ok(await _quizService.GetPopularAsync(count));

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId)
    {
        if (categoryId.HasValue)
            return Ok(await _quizService.GetByCategoryAsync(categoryId.Value));
        return Ok(await _quizService.GetPopularAsync(50));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        var quiz = await _quizService.GetDetailAsync(id);
        if (quiz == null) return NotFound();
        return Ok(quiz);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(CreateQuizDto dto)
    {
        var quiz = await _quizService.CreateAsync(dto);
        if (quiz == null) return BadRequest(new { message = "Invalid difficulty. Use: Easy, Medium or Hard" });
        return CreatedAtAction(nameof(GetDetail), new { id = quiz.Id }, quiz);
    }
}
