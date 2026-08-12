using OrderEntity = AutonomousFleet.Services.Order.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;

namespace AutonomousFleet.Services.Order.Persistence.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(
        DbContextOptions<OrderDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderEntity> Orders => Set<OrderEntity>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrderDbContext).Assembly
        );

        base.OnModelCreating(modelBuilder);
    }
}