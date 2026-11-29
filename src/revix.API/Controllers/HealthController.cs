using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Revix.Infrastructure;

namespace Revix.API.Controllers;

[ApiController]
[Route("Health")]
public class HealthController : ControllerBase
{
    private readonly RevixDbContext _db;
    private readonly ILogger<HealthController> _logger;

    public HealthController(RevixDbContext db, ILogger<HealthController>  logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
   public IActionResult Get()=>  Ok(new {status = "ok", timestamp = DateTime.UtcNow});


   [HttpGet("db")]
   public async Task<IActionResult> Db(CancellationToken cancellationToken)
   {
        try
        {
            var userCount = await _db.Users.CountAsync(cancellationToken);
            return Ok(new { status = "ok", database = "reachable", users = userCount, timestamp = DateTime.UtcNow });
        }
        catch( Exception ex)
        {
              _logger.LogError(ex, "Database health check failed");
            return StatusCode(503, new { status = "error", database = "unreachable", timestamp = DateTime.UtcNow });
        }
   }
    
}

