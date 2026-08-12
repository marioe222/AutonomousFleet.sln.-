using OrderEntity = AutonomousFleet.Services.Order.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutonomousFleet.Services.Order.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(
        EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(order => order.Id);

        builder.Property(order => order.Id)
            .ValueGeneratedNever();

        builder.Property(order => order.TenantId)
            .IsRequired();

        builder.Property(order => order.CustomerName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(order => order.DeliveryAddress)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(order => order.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(order => order.CreatedAt)
            .IsRequired();

        builder.Property(order => order.LastUpdatedAt)
            .IsRequired();

        builder.HasIndex(order => order.TenantId);
    }
}