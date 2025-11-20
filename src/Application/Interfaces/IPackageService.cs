using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Interfaces;

public interface IPackageService
{
    Task<PackageDto> CreateAsync(CreatePackageDto dto, Guid createdByClientId);
    Task<IEnumerable<PackageDto>> QueryAsync(string? tracking, string? sender, DateTime? from, DateTime? to);
    Task<PackageDto?> GetByIdAsync(int id);
}
