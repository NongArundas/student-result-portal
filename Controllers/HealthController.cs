using Microsoft.AspNetCore.Mvc;
using StudentResultPortal.Data;

namespace StudentResultPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public HealthController(AppDbContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    [HttpGet("db")]
    public async Task<IActionResult> CheckDatabase()
    {
        var canConnect = await _db.Database.CanConnectAsync();
        return canConnect
            ? Ok(new { status = "Connected to PostgreSQL" })
            : StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { status = "Cannot connect to PostgreSQL" });
    }

    [HttpGet("test-error")]
    public IActionResult TestGlobalError()
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        throw new KeyNotFoundException("Testing global 404 exception handler.");
    }
}
