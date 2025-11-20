using StarTechTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace StarTechTask.Infrastructure.Data;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<ClientApp> ClientApps { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<Manifest> Manifests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(entity.GetTableName().ToLower());

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(property.GetColumnName().ToLower());
            }
        }

        modelBuilder.Entity<ClientApp>()
            .HasIndex(c => c.ClientId)
            .IsUnique();
    }

}
