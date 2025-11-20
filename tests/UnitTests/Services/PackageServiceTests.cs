using StarTechTask.Application.Dtos;
using StarTechTask.Domain.Entities;
using StarTechTask.Infrastructure.Services;
using StarTechTask.Tests.Data;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;

namespace StarTechTask.Tests.Services;

public class PackageServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreatePackage()
    {
        // Arrange
        var db = TestDbContextFactory.Create();
        var service = new PackageService(db, NullLogger<PackageService>.Instance);

        var dto = new CreatePackageDto
        (
            1,
            10,
            5,
            3,
            "Ali",
            "Vali",
            "Baku"
        );

        // Act
        var result = await service.CreateAsync(dto, Guid.NewGuid());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Weight, result.Weight);
        Assert.StartsWith("UR", result.TrackingNumber);
        Assert.Equal(dto.SenderName, result.SenderName);
    }
}
