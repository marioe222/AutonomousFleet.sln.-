using AutonomousFleet.Services.Fleet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutonomousFleet.Services.Fleet.Persistence.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(
        EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");

        builder.HasKey(vehicle => vehicle.Id);

        builder.Property(vehicle => vehicle.Id)
            .ValueGeneratedNever();

        builder.Property(vehicle => vehicle.TenantId)
            .IsRequired();

        builder.Property(vehicle => vehicle.RegistrationNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(vehicle => new
            {
                vehicle.TenantId,
                vehicle.RegistrationNumber
            })
            .IsUnique();

        builder.Property(vehicle => vehicle.Model)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(vehicle => vehicle.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(vehicle => vehicle.BatteryLevel)
            .IsRequired()
            .HasPrecision(5, 2);

        builder.Property(vehicle => vehicle.Latitude)
            .IsRequired()
            .HasPrecision(9, 6);

        builder.Property(vehicle => vehicle.Longitude)
            .IsRequired()
            .HasPrecision(9, 6);

        builder.Property(vehicle => vehicle.CreatedAt)
            .IsRequired();

        builder.Property(vehicle => vehicle.LastUpdatedAt)
            .IsRequired();
    }
}