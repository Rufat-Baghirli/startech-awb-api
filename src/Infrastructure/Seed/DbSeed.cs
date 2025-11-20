using Microsoft.EntityFrameworkCore;
using StarTechTask.Domain.Entities;
using StarTechTask.Infrastructure.Data;
using StarTechTask.Infrastructure.Security;

namespace StarTechTask.Infrastructure.Seed
{
    public static class DbSeed
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            var secretService = new ClientSecretService();


            if (!await db.ClientApps.AnyAsync())
            {
                var client = new ClientApp
                {
                    Name = "Default Test Client",
                    ClientId = "test-client",
                    ClientSecretHash = secretService.HashSecret("secret123!"),
                    IsActive = true
                };

                await db.ClientApps.AddAsync(client);
                await db.SaveChangesAsync();

               
            }
        }
    }
}
