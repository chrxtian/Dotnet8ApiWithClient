using Dotnet8Api.Api.DTOs;
using Dotnet8Api.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet8Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VersionController : ControllerBase
{
    private readonly IVersionService _versionService;

    public VersionController(IVersionService versionService)
    {
        _versionService = versionService;
    }

    /// <summary>
    /// Get API version information
    /// </summary>
    /// <returns>Version information including build details</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiVersionDto), StatusCodes.Status200OK)]
    public ActionResult<ApiVersionDto> GetVersion()
    {
        var versionInfo = _versionService.GetVersionInfo();
        return Ok(versionInfo);
    }
}
