using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StarTechTask.Application.Dtos;
using StarTechTask.Application.Interfaces;
using StarTechTask.Domain.Entities;
using StarTechTask.Infrastructure.Data;

namespace StarTechTask.Infrastructure.Services;

public class PackageService : IPackageService
{
    private readonly AppDbContext _db;
    private readonly ILogger<PackageService> _logger;

    public PackageService(AppDbContext db, ILogger<PackageService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PackageDto> CreateAsync(CreatePackageDto dto, Guid createdByClientId)
    {
        _logger.LogInformation("Creating package for client {ClientId}, sender: {Sender}", createdByClientId, dto.SenderName);

        var pkg = new Package
        {
            Weight = dto.Weight,
            Length = dto.Length,
            Width = dto.Width,
            Height = dto.Height,
            SenderName = dto.SenderName,
            ReceiverName = dto.ReceiverName,
            ReceiverAddress = dto.ReceiverAddress,
            TrackingNumber = await GenerateUniqueTrackingAsync(),
            CreatedAt = DateTime.UtcNow,
            CreatedByClientId = createdByClientId
        };

        _db.Packages.Add(pkg);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Package {TrackingNumber} created for client {ClientId}", pkg.TrackingNumber, createdByClientId);
        return Map(pkg);
    }


    public async Task<IEnumerable<PackageDto>> QueryAsync(string? tracking, string? sender, DateTime? from, DateTime? to)
    {
        var q = _db.Packages.AsQueryable();

        if (!string.IsNullOrWhiteSpace(tracking))
            q = q.Where(p => p.TrackingNumber.Contains(tracking));
        if (!string.IsNullOrWhiteSpace(sender))
            q = q.Where(p => p.SenderName.Contains(sender));
        if (from.HasValue)
            q = q.Where(p => p.CreatedAt >= from.Value);
        if (to.HasValue)
            q = q.Where(p => p.CreatedAt <= to.Value);

        var list = await q.ToListAsync();
        return list.Select(Map);
    }

    public async Task<PackageDto?> GetByIdAsync(int id)
    {
        var p = await _db.Packages.FindAsync(id);
        return p == null ? null : Map(p);
    }

    private PackageDto Map(Package p) =>
        new PackageDto(p.Id, p.Weight, p.Length, p.Width, p.Height, p.SenderName, p.ReceiverName, p.ReceiverAddress, p.TrackingNumber, p.CreatedAt, p.CreatedByClientId);

    private async Task<string> GenerateUniqueTrackingAsync()
    {
        // Attempt a few times to create unique UR + 8 digits
        var rnd = new Random();
        for (int i = 0; i < 5; i++)
        {
            var num = rnd.Next(10_0000_00, 99_9999_99); // 8 digits
            var tn = $"UR{num}";
            var exists = await _db.Packages.AnyAsync(p => p.TrackingNumber == tn);
            if (!exists) return tn;
        }
        // fallback: use timestamp
        return $"UR{DateTime.UtcNow.Ticks % 1_0000_0000:D8}";
    }
}
