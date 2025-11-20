using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;

namespace StarTechTask.Api.Controllers;

[ApiController]
[Route("api/manifest")]
[Authorize]
public class ManifestController : ControllerBase
{
    private readonly IManifestService _svc;
    private readonly ILogger<ManifestController> _logger;

    public ManifestController(IManifestService svc, ILogger<ManifestController> logger)
    {
        _svc = svc;
        _logger = logger;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateManifestDto dto)
    {
        var clientIdClaim = User.FindFirst("client_db_id")?.Value;
        if (!Guid.TryParse(clientIdClaim, out var createdBy))
        {
            _logger.LogWarning("Invalid client claim");
            return Forbid();
        }

        _logger.LogInformation("Received manifest creation request from client {ClientId}", createdBy);
        var result = await _svc.CreateAsync(dto, createdBy);
        if (result == null)
        {
            _logger.LogWarning("Manifest creation failed for client {ClientId}, invalid packageIds", createdBy);
            return NotFound(new { message = "Some packageIds invalid or already assigned." });
        }

        _logger.LogInformation("Manifest {ManifestNumber} created for client {ClientId}", result.ManifestNumber, createdBy);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Fetching all manifests");
        var manifests = await _svc.GetAllAsync();
        return Ok(manifests);
    }

    [HttpGet("{manifestNumber}")]
    public async Task<IActionResult> GetByNumber(string manifestNumber)
    {
        _logger.LogInformation("Fetching manifest {ManifestNumber}", manifestNumber);
        var manifest = await _svc.GetByNumberAsync(manifestNumber);
        if (manifest == null)
        {
            _logger.LogWarning("Manifest {ManifestNumber} not found", manifestNumber);
            return NotFound();
        }
        return Ok(manifest);
    }
}
