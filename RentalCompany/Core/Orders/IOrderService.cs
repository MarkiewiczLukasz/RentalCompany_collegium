namespace Core.Orders;

public interface IOrderService
{
    Task<int> GetAvailabilityAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task PlaceOrderAsync(DateOnly startDate, DateOnly endDate, IReadOnlyList<OrderLineDto> lines, CancellationToken cancellationToken = default);
    Task AddItemAsync(int orderId, int modelId, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(int orderId, int itemId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(int page = 1, int pageSize = 50, CancellationToken cancellationToken = default);
    Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default);
}
