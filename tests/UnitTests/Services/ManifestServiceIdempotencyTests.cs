using StarTechTask.Application.Dtos;
using StarTechTask.Domain.Entities;
using StarTechTask.Infrastructure.Services;
using StarTechTask.Tests.Data;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;

namespace StarTechTask.Tests.Services;

public class ManifestServiceIdempotencyTests
{
    [Fact]
    public async Task CreateAsync_ShouldReturnExistingManifest_WhenSamePackagesUsed()
    {
        // Arrange
        var db = TestDbContextFactory.Create();
        var svc = new ManifestService(db, NullLogger<ManifestService>.Instance);

        var clientId = Guid.NewGuid();

        // Seed paket
        var package1 = new Package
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

        var package2 = new Package
        {
            Weight = 3,
            Length = 12,
            Width = 6,
            Height = 4,
            SenderName = "Sara",
            ReceiverName = "John",
            ReceiverAddress = "Baku",
            TrackingNumber = "UR87654321",
            CreatedByClientId = clientId
        };

        db.Packages.AddRange(package1, package2);
        await db.SaveChangesAsync();

        var dto = new CreateManifestDto(
            "J2001",
            "GYD",
            "IST",
            DateTime.UtcNow,
            new List<int> { package1.Id, package2.Id }
        );

        // Act: birinci manifest yaradılır
        var firstManifest = await svc.CreateAsync(dto, clientId);

        // Act: eyni paketlə ikinci dəfə yaratmağa çalışırıq
        var secondManifest = await svc.CreateAsync(dto, clientId);

        // Assert
        Assert.NotNull(firstManifest);
        Assert.NotNull(secondManifest);
        Assert.Equal(firstManifest.ManifestNumber, secondManifest.ManifestNumber); // eyni manifest qaytarılmalıdır
        Assert.Equal(2, secondManifest.Packages.Count); // paket sayı dəyişməməlidir
    }
}
