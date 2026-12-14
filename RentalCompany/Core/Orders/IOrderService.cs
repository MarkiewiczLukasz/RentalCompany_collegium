namespace Core.Orders;

public interface IOrderService
{
    Task<int> GetAvailabilityAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task PlaceOrderAsync(DateOnly startDate, DateOnly endDate, IReadOnlyList<OrderLine> lines, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderInfo>> GetMyOrdersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderInfo>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task CancelOrderAsync(int orderId, CancellationToken cancellationToken = default);
}
