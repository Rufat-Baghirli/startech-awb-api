using StarTechTask.Application.Dtos;
using StarTechTask.Infrastructure.Services;
using StarTechTask.Domain.Entities;
using Xunit;
using StarTechTask.Tests.Data;
using Microsoft.Extensions.Logging.Abstractions;

namespace StarTechTask.Tests.Services;

public class ManifestServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldCreateManifest_WhenPackagesValid()
    {
        // Arrange
        var db = TestDbContextFactory.Create();
        var svc = new ManifestService(db, NullLogger<ManifestService>.Instance);

        // Seed paket
        var clientId = Guid.NewGuid();
        var package = new Package
        {
            Weight = 2,
            Length = 10,
            Width = 5,
            Height = 3,
            SenderName = "Ali",
            ReceiverName = "Vali",
            ReceiverAddress = "Baku",
            TrackingNumber = "UR12345678",
            CreatedByClientId = clientId
        };
        db.Packages.Add(package);
        await db.SaveChangesAsync();

        var dto = new CreateManifestDto(
            "J2001",
            "GYD",
            "IST",
            DateTime.UtcNow,
            new List<int> { package.Id }
        );

        // Act
        var manifest = await svc.CreateAsync(dto, clientId);

        // Assert
        Assert.NotNull(manifest);
        Assert.Equal("J2001", manifest.FlightNumber);
        Assert.Single(manifest.Packages);
        Assert.Equal(package.Id, manifest.Packages.First().Id);
    }
}
