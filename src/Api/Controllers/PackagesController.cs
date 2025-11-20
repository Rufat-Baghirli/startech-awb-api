using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;

namespace StarTechTask.Api.Controllers;

[ApiController]
[Route("api/packages")]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly IPackageService _svc;
    private readonly ILogger<PackagesController> _logger;

    public PackagesController(IPackageService svc, ILogger<PackagesController> logger)
    {
        _svc = svc;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePackageDto dto)
    {
        var clientIdClaim = User.FindFirst("client_db_id")?.Value;
        if (!Guid.TryParse(clientIdClaim, out var createdBy))
        {
            _logger.LogWarning("Invalid client claim during package creation");
            return Forbid();
        }

        _logger.LogInformation("Creating package for client {ClientId}, sender {Sender}", createdBy, dto.SenderName);
        var pkg = await _svc.CreateAsync(dto, createdBy);
        _logger.LogInformation("Package {TrackingNumber} created for client {ClientId}", pkg.TrackingNumber, createdBy);

        return CreatedAtAction(nameof(GetById), new { id = pkg.Id }, pkg);
    }

    [HttpGet]
    public async Task<IActionResult> Query([FromQuery] string? tracking, [FromQuery] string? sender,
                                           [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        _logger.LogInformation("Querying packages with filters: tracking={Tracking}, sender={Sender}, from={From}, to={To}",
            tracking, sender, from, to);

        var packages = await _svc.QueryAsync(tracking, sender, from, to);
        return Ok(packages);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("Fetching package by id: {Id}", id);

        var pkg = await _svc.GetByIdAsync(id);
        if (pkg == null)
        {
            _logger.LogWarning("Package with id {Id} not found", id);
            return NotFound();
        }

        return Ok(pkg);
    }
}
