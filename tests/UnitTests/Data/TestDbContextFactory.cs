using Microsoft.EntityFrameworkCore;
using StarTechTask.Infrastructure.Data;

namespace StarTechTask.Tests.Data
{
    public static class TestDbContextFactory
    {
        public static AppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // hər test üçün təmiz DB
                .Options;

            var db = new AppDbContext(options);
            db.Database.EnsureCreated();
            return db;
        }
    }
}
