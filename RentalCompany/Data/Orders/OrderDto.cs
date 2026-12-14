using Data.Entities;

namespace Data.Orders;

public sealed record OrderDto(int Id, DateOnly StartDate, DateOnly EndDate, RentalOrderStatus Status, DateTime CreatedAt,
    string CustomerName, IReadOnlyList<OrderItemDto> Items);
