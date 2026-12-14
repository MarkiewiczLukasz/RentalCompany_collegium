using Data.Orders;

namespace Tests.Orders;

internal sealed class FakeOrderRepository : IOrderRepository
{
    public int? CustomerId { get; set; } = 1;

    public bool Result { get; set; } = true;

    public List<OrderDto> Orders { get; } = [];

    public NewOrder? CreatedOrder { get; private set; }

    public int? CancelledForCustomerId { get; private set; }

    public bool CancelCalled { get; private set; }

    public Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default)
        => Task.FromResult(CustomerId);

    public Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        => Task.FromResult(3);

    public Task<bool> CreateOrderAsync(NewOrder order, CancellationToken cancellationToken = default)
    {
        CreatedOrder = order;
        return Task.FromResult(Result);
    }

    public Task<IReadOnlyList<OrderDto>> GetOrdersAsync(int? customerId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<OrderDto>>(Orders);

    public Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default)
    {
        CancelCalled = true;
        CancelledForCustomerId = customerId;
        return Task.FromResult(Result);
    }
}
