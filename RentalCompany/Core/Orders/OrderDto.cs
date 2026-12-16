namespace Core.Orders;

public sealed record OrderDto(int Id, DateOnly StartDate, DateOnly EndDate, OrderStatus Status, DateTime CreatedAt,
    string CustomerName, IReadOnlyList<OrderItemDto> Items, IReadOnlyList<ChargeDto> Charges, decimal TotalPrice);
