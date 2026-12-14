namespace Core.Orders;

public interface IOrderService
{
    Task<int> GetAvailabilityAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task PlaceOrderAsync(DateOnly startDate, DateOnly endDate, IReadOnlyList<OrderLineDto> lines, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default);
}
