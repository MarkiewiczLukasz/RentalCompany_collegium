namespace Data.Orders;

public interface IOrderRepository
{
    Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<bool> CreateOrderAsync(int customerId, DateOnly startDate, DateOnly endDate, IReadOnlyList<NewOrderLine> lines,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderDto>> GetOrdersAsync(int? customerId, CancellationToken cancellationToken = default);
    Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default);
}
