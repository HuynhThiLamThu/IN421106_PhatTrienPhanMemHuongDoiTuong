namespace CarDealership.Domain.Entities;

public enum OrderStatus { Pending, Confirmed, Cancelled }

public class OrderStatusChange
{
    public int Id { get; private set; }
    public string OrderId { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public DateTimeOffset ChangedAt { get; private set; }

    private OrderStatusChange() { }

    private OrderStatusChange(string orderId, OrderStatus status)
    {
        OrderId = orderId;
        Status = status;
        ChangedAt = DateTimeOffset.UtcNow;
    }

    public static OrderStatusChange Create(string orderId, OrderStatus status)
    {
        if (string.IsNullOrWhiteSpace(orderId)) throw new ArgumentException("Thiếu mã đơn hàng.");
        return new(orderId, status);
    }
}
