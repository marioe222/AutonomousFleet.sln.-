namespace AutonomousFleet.Services.Fleet.Domain.Entities;

public enum VehicleStatus
{
    Available,
    Assigned,
    InTransit,
    Charging,
    Offline,
    Maintenance
}

public class Vehicle
{
    private Vehicle()
    {
    }

    public Vehicle(
        Guid tenantId,
        string registrationNumber,
        string model,
        decimal batteryLevel,
        decimal latitude,
        decimal longitude)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException(
                "Tenant ID is required"
            );

        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new ArgumentException(
                "Registration number is required"
            );

        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException(
                "Vehicle model is required"
            );

        if (batteryLevel < 0 || batteryLevel > 100)
            throw new ArgumentException(
                "Battery level must be between 0 and 100"
            );

        if (latitude < -90 || latitude > 90)
            throw new ArgumentException(
                "Latitude must be between -90 and 90"
            );

        if (longitude < -180 || longitude > 180)
            throw new ArgumentException(
                "Longitude must be between -180 and 180"
            );

        Id = Guid.NewGuid();

        TenantId = tenantId;

        RegistrationNumber = registrationNumber;

        Model = model;

        BatteryLevel = batteryLevel;

        Latitude = latitude;

        Longitude = longitude;

        Status = VehicleStatus.Available;

        CreatedAt = DateTime.UtcNow;

        LastUpdatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string RegistrationNumber { get; private set; }

    public string Model { get; private set; }

    public VehicleStatus Status { get; private set; }

    public decimal BatteryLevel { get; private set; }

    public decimal Latitude { get; private set; }

    public decimal Longitude { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime LastUpdatedAt { get; private set; }


    public void UpdateBatteryLevel(decimal batteryLevel)
    {
        if (batteryLevel < 0 || batteryLevel > 100)
            throw new ArgumentException(
                "Battery level must be between 0 and 100"
            );

        BatteryLevel = batteryLevel;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void UpdateLocation(
        decimal latitude,
        decimal longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException(
                "Latitude must be between -90 and 90"
            );

        if (longitude < -180 || longitude > 180)
            throw new ArgumentException(
                "Longitude must be between -180 and 180"
            );

        Latitude = latitude;

        Longitude = longitude;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void SetAvailable()
    {
        if (Status == VehicleStatus.Maintenance)
            throw new InvalidOperationException(
                "Vehicle under maintenance cannot become available"
            );

        Status = VehicleStatus.Available;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Assign()
    {
        if (Status != VehicleStatus.Available)
            throw new InvalidOperationException(
                $"Vehicle cannot be assigned from {Status} state"
            );

        Status = VehicleStatus.Assigned;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void StartTransit()
    {
        if (Status != VehicleStatus.Assigned)
            throw new InvalidOperationException(
                $"Vehicle cannot start transit from {Status} state"
            );

        Status = VehicleStatus.InTransit;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void StartCharging()
    {
        if (Status == VehicleStatus.InTransit)
            throw new InvalidOperationException(
                "Vehicle in transit cannot start charging"
            );

        Status = VehicleStatus.Charging;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void SetOffline()
    {
        Status = VehicleStatus.Offline;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void SetMaintenance()
    {
        Status = VehicleStatus.Maintenance;

        LastUpdatedAt = DateTime.UtcNow;
    }
}