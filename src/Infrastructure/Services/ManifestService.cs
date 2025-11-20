using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;
using StarTechTask.Domain.Entities;
using StarTechTask.Infrastructure.Data;

namespace StarTechTask.Infrastructure.Services;

public class ManifestService : IManifestService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ManifestService> _logger;

    public ManifestService(AppDbContext db, ILogger<ManifestService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ManifestDto?> CreateAsync(CreateManifestDto dto, Guid createdByClientId)
    {
        _logger.LogInformation("Creating manifest for client {ClientId} with packages: {PackageIds}", createdByClientId, dto.PackageIds);

        var packages = await _db.Packages
            .Where(p => dto.PackageIds.Contains(p.Id))
            .ToListAsync();

        if (packages.Count != dto.PackageIds.Count)
        {
            _logger.LogWarning("Some packageIds are invalid: {PackageIds}", dto.PackageIds);
            return null;
        }

        var existingManifest = await _db.Manifests
            .Include(m => m.Packages)
            .FirstOrDefaultAsync(m => m.Packages.All(p => dto.PackageIds.Contains(p.Id))
                                      && m.Packages.Count == dto.PackageIds.Count);

        if (existingManifest != null)
        {
            _logger.LogInformation("Manifest already exists: {ManifestNumber}", existingManifest.ManifestNumber);
            return MapToDto(existingManifest);
        }

        var totalWeight = packages.Sum(p => p.Weight);
        var datePart = dto.DepartureDate.ToString("yyyyMMdd");
        var seqCount = await _db.Manifests.CountAsync(m => m.CreatedAt.Date == DateTime.UtcNow.Date);
        var manifestNumber = $"AWB-{datePart}-{seqCount + 1:D4}";

        var manifest = new Manifest
        {
            ManifestNumber = manifestNumber,
            FlightNumber = dto.FlightNumber,
            DepartureAirport = dto.DepartureAirport,
            ArrivalAirport = dto.ArrivalAirport,
            DepartureDate = dto.DepartureDate,
            TotalWeight = totalWeight,
            CreatedAt = DateTime.UtcNow,
            CreatedByClientId = createdByClientId,
            Packages = packages
        };

        _db.Manifests.Add(manifest);
        foreach (var p in packages) p.Manifest = manifest;

        await _db.SaveChangesAsync();

        _logger.LogInformation("Manifest {ManifestNumber} created successfully", manifestNumber);
        return MapToDto(manifest);
    }


    // Mapping helper
    private ManifestDto MapToDto(Manifest m) =>
        new ManifestDto(
            m.ManifestNumber,
            m.FlightNumber,
            m.DepartureAirport,
            m.ArrivalAirport,
            m.DepartureDate,
            m.TotalWeight,
            m.Packages.Select(p => new PackageDto(
                p.Id, p.Weight, p.Length, p.Width, p.Height,
                p.SenderName, p.ReceiverName, p.ReceiverAddress,
                p.TrackingNumber, p.CreatedAt, p.CreatedByClientId
            )).ToList(),
            m.CreatedAt,
            m.CreatedByClientId
        );

    public async Task<List<ManifestDto>> GetAllAsync()
    {
        var manifests = await _db.Manifests
            .Include(m => m.Packages)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return manifests.Select(m => new ManifestDto(
            m.ManifestNumber,
            m.FlightNumber,
            m.DepartureAirport,
            m.ArrivalAirport,
            m.DepartureDate,
            m.TotalWeight,
            m.Packages.Select(p => new PackageDto(
                p.Id,
                p.Weight,
                p.Length,
                p.Width,
                p.Height,
                p.SenderName,
                p.ReceiverName,
                p.ReceiverAddress,
                p.TrackingNumber,
                p.CreatedAt,
                p.CreatedByClientId
            )).ToList(),
            m.CreatedAt,
            m.CreatedByClientId
        )).ToList();
    }


    public async Task<ManifestDto?> GetByNumberAsync(string manifestNumber)
    {
        var manifest = await _db.Manifests
            .Include(m => m.Packages)
            .FirstOrDefaultAsync(m => m.ManifestNumber == manifestNumber);

        if (manifest == null)
            return null;

        return new ManifestDto(
            manifest.ManifestNumber,
            manifest.FlightNumber,
            manifest.DepartureAirport,
            manifest.ArrivalAirport,
            manifest.DepartureDate,
            manifest.TotalWeight,
            manifest.Packages.Select(p => new PackageDto(
                p.Id,
                p.Weight,
                p.Length,
                p.Width,
                p.Height,
                p.SenderName,
                p.ReceiverName,
                p.ReceiverAddress,
                p.TrackingNumber,
                p.CreatedAt,
                p.CreatedByClientId
            )).ToList(),
            manifest.CreatedAt,
            manifest.CreatedByClientId
        );
    }
}
