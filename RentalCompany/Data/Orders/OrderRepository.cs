using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Orders;

internal sealed class OrderRepository(IServiceScopeFactory scopeFactory) : IOrderRepository
{
    public async Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await db.CustomerProfiles
            .Where(profile => profile.UserId == userId)
            .Select(profile => (int?)profile.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await AvailableUnits(db, modelId, startDate, endDate).CountAsync(cancellationToken);
    }

    public async Task<bool> CreateOrderAsync(int customerId, DateOnly startDate, DateOnly endDate, IReadOnlyList<NewOrderLine> lines,
        CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var modelIds = lines.Select(line => line.ModelId).ToArray();
        await db.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM \"EquipmentUnits\" WHERE \"ModelId\" = ANY({modelIds}) FOR UPDATE", cancellationToken);

        var prices = await db.EquipmentModels
            .Where(model => modelIds.Contains(model.Id) && !model.IsArchived)
            .ToDictionaryAsync(model => model.Id, model => model.DailyRate, cancellationToken);

        var items = new List<RentalOrderItem>();
        foreach (var line in lines)
        {
            if (!prices.TryGetValue(line.ModelId, out var dailyRate))
            {
                return false;
            }

            var unitIds = await AvailableUnits(db, line.ModelId, startDate, endDate)
                .OrderBy(unit => unit.Id)
                .Select(unit => unit.Id)
                .Take(line.Quantity)
                .ToListAsync(cancellationToken);
            if (unitIds.Count < line.Quantity)
            {
                return false;
            }

            items.AddRange(unitIds.Select(unitId => new RentalOrderItem { UnitId = unitId, DailyRate = dailyRate }));
        }

        db.RentalOrders.Add(new RentalOrder
        {
            CustomerId = customerId,
            StartDate = startDate,
            EndDate = endDate,
            Status = RentalOrderStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            Items = items
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(int? customerId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await db.RentalOrders
            .Where(order => customerId == null || order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new OrderDto(order.Id, order.StartDate, order.EndDate, order.Status, order.CreatedAt,
                order.Customer.FirstName + " " + order.Customer.LastName,
                order.Items.Select(item => new OrderItemDto(item.UnitId, item.Unit.Model.Name, item.DailyRate)).ToList()))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        var updated = await db.RentalOrders
            .Where(order => order.Id == orderId && order.Status == RentalOrderStatus.Pending
                && (customerId == null || order.CustomerId == customerId))
            .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, RentalOrderStatus.Cancelled), cancellationToken);
        return updated > 0;
    }

    private static IQueryable<EquipmentUnit> AvailableUnits(RentalDbContext db, int modelId, DateOnly startDate, DateOnly endDate)
        => db.EquipmentUnits.Where(unit => unit.ModelId == modelId && !unit.IsArchived && !unit.Model.IsArchived
            && !db.RentalOrderItems.Any(item => item.UnitId == unit.Id
                && (item.Order.Status == RentalOrderStatus.Pending || item.Order.Status == RentalOrderStatus.Active)
                && item.Order.StartDate <= endDate && item.Order.EndDate >= startDate)
            && !db.MaintenanceRecords.Any(record => record.UnitId == unit.Id
                && record.StartDate <= endDate && (record.EndDate == null || record.EndDate >= startDate)));
}
