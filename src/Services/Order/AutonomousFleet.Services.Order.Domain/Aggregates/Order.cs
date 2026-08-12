namespace AutonomousFleet.Services.Order.Domain.Entities;

public enum OrderStatus
{
    Created,
    Queued,
    Assigned,
    Running,
    Completed,
    Failed,
    Cancelled
}

public class Order
{
    private Order()
    {
    }

    public Order(
        Guid tenantId,
        string customerName,
        string deliveryAddress)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException(
                "Tenant ID is required"
            );

        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException(
                "Customer name is required"
            );

        if (string.IsNullOrWhiteSpace(deliveryAddress))
            throw new ArgumentException(
                "Delivery address is required"
            );

        Id = Guid.NewGuid();

        TenantId = tenantId;

        CustomerName = customerName;

        DeliveryAddress = deliveryAddress;

        Status = OrderStatus.Created;

        CreatedAt = DateTime.UtcNow;

        LastUpdatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public string CustomerName { get; private set; }

    public string DeliveryAddress { get; private set; }

    public OrderStatus Status { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime LastUpdatedAt { get; private set; }


    public void Queue()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException(
                $"Order cannot be queued from {Status} state"
            );

        Status = OrderStatus.Queued;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Assign()
    {
        if (Status != OrderStatus.Queued)
            throw new InvalidOperationException(
                $"Order cannot be assigned from {Status} state"
            );

        Status = OrderStatus.Assigned;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Start()
    {
        if (Status != OrderStatus.Assigned)
            throw new InvalidOperationException(
                $"Order cannot start from {Status} state"
            );

        Status = OrderStatus.Running;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Complete()
    {
        if (Status != OrderStatus.Running)
            throw new InvalidOperationException(
                $"Order cannot be completed from {Status} state"
            );

        Status = OrderStatus.Completed;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Fail()
    {
        if (Status != OrderStatus.Assigned &&
            Status != OrderStatus.Running)
        {
            throw new InvalidOperationException(
                $"Order cannot fail from {Status} state"
            );
        }

        Status = OrderStatus.Failed;

        LastUpdatedAt = DateTime.UtcNow;
    }


    public void Cancel()
    {
        if (Status == OrderStatus.Completed ||
            Status == OrderStatus.Failed ||
            Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException(
                $"Order cannot be cancelled from {Status} state"
            );
        }

        Status = OrderStatus.Cancelled;

        LastUpdatedAt = DateTime.UtcNow;
    }
}