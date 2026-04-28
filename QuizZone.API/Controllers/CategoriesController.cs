using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizZone.API.Data;
using QuizZone.API.DTOs;

namespace QuizZone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cats = await _db.Categories
            .Select(c => new CategoryDto(c.Id, c.Name, c.TagClass, c.BgColor, c.TextColor))
            .ToListAsync();
        return Ok(cats);
    }
}
