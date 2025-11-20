using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Interfaces;

public interface IManifestService
{
    /// <summary>
    /// Creates a manifest from package ids; returns ManifestDto or null if any package id invalid.
    /// </summary>
    Task<ManifestDto?> CreateAsync(CreateManifestDto dto, Guid createdByClientId);
    Task<List<ManifestDto>> GetAllAsync();
    Task<ManifestDto?> GetByNumberAsync(string manifestNumber);
}
