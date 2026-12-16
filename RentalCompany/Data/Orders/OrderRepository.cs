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

    public Task<RentalOrder?> GetOrderAsync(int orderId, CancellationToken cancellationToken = default)
        => UseDbAsync(db => OrdersWithDetails(db).FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken));

    public async Task<IReadOnlyList<RentalOrder>> GetOrdersAsync(int? customerId, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => OrdersWithDetails(db)
            .Where(order => customerId == null || order.CustomerId == customerId)
            .OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken));

    public async Task<bool> CancelOrderAsync(int orderId, int? customerId, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.RentalOrders
            .Where(order => order.Id == orderId && order.Status == RentalOrderStatus.Pending
                && (customerId == null || order.CustomerId == customerId))
            .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, RentalOrderStatus.Cancelled), cancellationToken)) > 0;

    private static IQueryable<RentalOrder> OrdersWithDetails(RentalDbContext db)
        => db.RentalOrders
            .AsNoTracking()
            .Include(order => order.Customer)
            .Include(order => order.Items).ThenInclude(item => item.Unit).ThenInclude(unit => unit.Model);

    private static IQueryable<EquipmentUnit> AvailableUnits(RentalDbContext db, int modelId, DateOnly startDate, DateOnly endDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return db.EquipmentUnits.Where(unit => unit.ModelId == modelId && !unit.IsArchived && !unit.Model.IsArchived
            && !db.RentalOrderItems.Any(item => item.UnitId == unit.Id && item.Order.StartDate <= endDate
                && ((item.Order.Status == RentalOrderStatus.Pending && item.Order.EndDate >= startDate)
                    || (item.Order.Status == RentalOrderStatus.Active && (item.Order.EndDate >= startDate || item.Order.EndDate < today))))
            && !db.MaintenanceRecords.Any(record => record.UnitId == unit.Id
                && record.StartDate <= endDate && (record.EndDate == null || record.EndDate >= startDate)));
    }
}
