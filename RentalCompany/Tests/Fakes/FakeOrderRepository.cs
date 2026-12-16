using Data.Entities;
using Data.Orders;

namespace Tests.Fakes;

internal sealed class FakeOrderRepository : IOrderRepository
{
    public int? CustomerId { get; set; } = 1;

    public bool Result { get; set; } = true;

    public List<RentalOrder> Orders { get; } = [];

    public RentalOrder? Order { get; set; }

    public bool OrderCreated { get; private set; }

    public int CreatedForCustomerId { get; private set; }

    public DateOnly CreatedStartDate { get; private set; }

    public IReadOnlyList<(int ModelId, int Quantity)> CreatedLines { get; private set; } = [];

    public int? CancelledForCustomerId { get; private set; }

    public bool CancelCalled { get; private set; }

    public Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default)
        => Task.FromResult(CustomerId);

    public Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        => Task.FromResult(3);

    public Task<bool> CreateOrderAsync(int customerId, DateOnly startDate, DateOnly endDate, IReadOnlyList<(int ModelId, int Quantity)> lines,
        CancellationToken cancellationToken = default)
    {
        OrderCreated = true;
        CreatedForCustomerId = customerId;
        CreatedStartDate = startDate;
        CreatedLines = lines;
        return Task.FromResult(Result);
    }

    public Task<RentalOrder?> GetOrderAsync(int orderId, CancellationToken cancellationToken = default)
        => Task.FromResult(Order);

    public Task<IReadOnlyList<RentalOrder>> GetOrdersAsync(int? customerId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<RentalOrder>>(Orders);

    public Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default)
    {
        CancelCalled = true;
        CancelledForCustomerId = customerId;
        return Task.FromResult(Result);
    }
}
