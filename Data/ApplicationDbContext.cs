using Microsoft.EntityFrameworkCore;
using M9AV3PROJECTE.Models;

namespace M9AV3PROJECTE.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<EnergyConsumption> EnergyConsumptions => Set<EnergyConsumption>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EnergyConsumption>()
            .HasIndex(e => new { e.City, e.Month });

        modelBuilder.Entity<EnergyConsumption>()
            .Property(e => e.Kwh)
            .HasPrecision(10, 2);
    }
}
