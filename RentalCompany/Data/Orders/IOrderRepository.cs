using Data.Entities;

namespace Data.Orders;

public interface IOrderRepository
{
    Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<bool> CreateOrderAsync(int customerId, DateOnly startDate, DateOnly endDate, IReadOnlyList<(int ModelId, int Quantity)> lines,
        CancellationToken cancellationToken = default);
    Task<bool> AddItemAsync(int orderId, int modelId, CancellationToken cancellationToken = default);
    Task<bool> RemoveItemAsync(int orderId, int itemId, CancellationToken cancellationToken = default);
    Task<RentalOrder?> GetOrderAsync(int orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RentalOrder>> GetOrdersAsync(int? customerId, int skip, int take, CancellationToken cancellationToken = default);
    Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default);
}
