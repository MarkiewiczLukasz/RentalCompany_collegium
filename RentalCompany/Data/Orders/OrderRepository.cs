using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Orders;

internal sealed class OrderRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), IOrderRepository
{
    public Task<int?> GetCustomerIdAsync(string userId, CancellationToken cancellationToken = default)
        => UseDbAsync(db => db.CustomerProfiles
            .Where(profile => profile.UserId == userId)
            .Select(profile => (int?)profile.Id)
            .FirstOrDefaultAsync(cancellationToken));

    public Task<int> CountAvailableUnitsAsync(int modelId, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
        => UseDbAsync(db => AvailableUnits(db, modelId, startDate, endDate).CountAsync(cancellationToken));

    public Task<bool> CreateOrderAsync(int customerId, DateOnly startDate, DateOnly endDate, IReadOnlyList<(int ModelId, int Quantity)> lines,
        CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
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
        });

    public Task<bool> AddItemAsync(int orderId, int modelId, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            await LockOrderAsync(db, orderId, cancellationToken);
            await db.Database.ExecuteSqlAsync(
                $"SELECT 1 FROM \"EquipmentUnits\" WHERE \"ModelId\" = {modelId} FOR UPDATE", cancellationToken);

            var order = await db.RentalOrders.FirstOrDefaultAsync(
                order => order.Id == orderId && order.Status == RentalOrderStatus.Pending, cancellationToken);
            var dailyRate = await db.EquipmentModels
                .Where(model => model.Id == modelId && !model.IsArchived)
                .Select(model => (decimal?)model.DailyRate)
                .FirstOrDefaultAsync(cancellationToken);
            if (order is null || dailyRate is null)
            {
                return false;
            }

            var unitId = await AvailableUnits(db, modelId, order.StartDate, order.EndDate)
                .OrderBy(unit => unit.Id)
                .Select(unit => (int?)unit.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (unitId is null)
            {
                return false;
            }

            db.RentalOrderItems.Add(new RentalOrderItem { OrderId = orderId, UnitId = unitId.Value, DailyRate = dailyRate.Value });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        });

    public Task<bool> RemoveItemAsync(int orderId, int itemId, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            await LockOrderAsync(db, orderId, cancellationToken);
            var canRemove = await db.RentalOrders.AnyAsync(order => order.Id == orderId && order.Status == RentalOrderStatus.Pending, cancellationToken)
                && await db.RentalOrderItems.CountAsync(item => item.OrderId == orderId, cancellationToken) > 1;
            var removed = canRemove && await db.RentalOrderItems
                .Where(item => item.Id == itemId && item.OrderId == orderId)
                .ExecuteDeleteAsync(cancellationToken) > 0;
            if (!removed)
            {
                return false;
            }

            await transaction.CommitAsync(cancellationToken);
            return true;
        });

    public Task<RentalOrder?> GetOrderAsync(int orderId, CancellationToken cancellationToken = default)
        => UseDbAsync(db => OrdersWithDetails(db).FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken));

    public async Task<IReadOnlyList<RentalOrder>> GetOrdersAsync(int? customerId, int skip, int take,
        CancellationToken cancellationToken = default)
        => await UseDbAsync(db => OrdersWithDetails(db)
            .Where(order => customerId == null || order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .ThenByDescending(order => order.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken));

    public async Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.RentalOrders
            .Where(order => order.Id == orderId && order.Status == RentalOrderStatus.Pending
                && (customerId == null || order.CustomerId == customerId))
            .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, RentalOrderStatus.Cancelled), cancellationToken)) > 0;

    private static Task LockOrderAsync(RentalDbContext db, int orderId, CancellationToken cancellationToken)
        => db.Database.ExecuteSqlAsync($"SELECT 1 FROM \"RentalOrders\" WHERE \"Id\" = {orderId} FOR UPDATE", cancellationToken);

    internal static IQueryable<RentalOrder> OrdersWithDetails(RentalDbContext db)
        => db.RentalOrders
            .AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Items).ThenInclude(item => item.Unit).ThenInclude(unit => unit.Model)
            .Include(order => order.Items).ThenInclude(item => item.Inspection);

    private static IQueryable<EquipmentUnit> AvailableUnits(RentalDbContext db, int modelId, DateOnly startDate, DateOnly endDate)
        => AvailableUnits(db, startDate, endDate).Where(unit => unit.ModelId == modelId);

    internal static IQueryable<EquipmentUnit> AvailableUnits(RentalDbContext db, DateOnly startDate, DateOnly endDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        var reservedUnitIds = db.RentalOrderItems
            .Where(item => item.Order.Status == RentalOrderStatus.Pending
                && item.Order.StartDate <= endDate && item.Order.EndDate >= startDate)
            .Select(item => item.UnitId);

        var rentedUnitIds = db.RentalOrderItems
            .Where(item => item.Order.Status == RentalOrderStatus.Active
                && item.Order.StartDate <= endDate && (item.Order.EndDate >= startDate || item.Order.EndDate < today))
            .Select(item => item.UnitId);

        var unitIdsInRepair = db.MaintenanceRecords
            .Where(record => record.StartDate <= endDate && (record.EndDate == null || record.EndDate >= startDate))
            .Select(record => record.UnitId);

        return db.EquipmentUnits.Where(unit => !unit.IsArchived
            && !unit.Model.IsArchived
            && !reservedUnitIds.Contains(unit.Id)
            && !rentedUnitIds.Contains(unit.Id)
            && !unitIdsInRepair.Contains(unit.Id));
    }
}
