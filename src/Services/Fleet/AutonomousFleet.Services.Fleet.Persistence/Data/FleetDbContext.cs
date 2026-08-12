using AutonomousFleet.Services.Fleet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutonomousFleet.Services.Fleet.Persistence.Data;

public class FleetDbContext : DbContext
{
    public FleetDbContext(
        DbContextOptions<FleetDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(FleetDbContext).Assembly
        );

        base.OnModelCreating(modelBuilder);
    }
}