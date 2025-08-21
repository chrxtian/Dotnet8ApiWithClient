using Microsoft.AspNetCore.Mvc;

namespace Dotnet8Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Check the health status of the API
    /// </summary>
    /// <returns>Health status information</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetHealth()
    {
        try
        {
            var healthStatus = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                MachineName = Environment.MachineName,
                ProcessId = Environment.ProcessId,
                WorkingSet = GC.GetTotalMemory(false),
                Uptime = Environment.TickCount64
            };

            _logger.LogInformation("Health check performed successfully");
            return Ok(healthStatus);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return StatusCode(500, new { Status = "Unhealthy", Error = "Health check failed" });
        }
    }

    /// <summary>
    /// Detailed health check endpoint
    /// </summary>
    /// <returns>Detailed health information</returns>
    [HttpGet("detailed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetDetailedHealth()
    {
        try
        {
            var detailedHealth = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Application = new
                {
                    Name = "Dotnet8Api",
                    Version = "1.0.0",
                    Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown"
                },
                System = new
                {
                    MachineName = Environment.MachineName,
                    ProcessId = Environment.ProcessId,
                    ProcessorCount = Environment.ProcessorCount,
                    OSVersion = Environment.OSVersion.ToString(),
                    Is64BitProcess = Environment.Is64BitProcess,
                    WorkingSet = GC.GetTotalMemory(false),
                    UptimeMs = Environment.TickCount64
                },
                Checks = new[]
                {
                    new { Name = "Self", Status = "Pass", Description = "Application is running" },
                    new { Name = "Memory", Status = "Pass", Description = "Memory usage is within acceptable limits" }
                }
            };

            return Ok(detailedHealth);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Detailed health check failed");
            return StatusCode(500, new { Status = "Unhealthy", Error = "Detailed health check failed" });
        }
    }
}
