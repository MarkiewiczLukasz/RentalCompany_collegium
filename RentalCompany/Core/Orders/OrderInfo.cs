namespace Core.Orders;

public sealed record OrderInfo(int Id, DateOnly StartDate, DateOnly EndDate, OrderStatus Status, DateTime CreatedAt,
    string CustomerName, IReadOnlyList<OrderItemInfo> Items, decimal TotalPrice);
