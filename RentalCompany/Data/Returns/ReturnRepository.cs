using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Returns;

internal sealed class ReturnRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), IReturnRepository
{
    private const string DefaultDamageDescription = "Uszkodzenie stwierdzone przy zwrocie.";

    public Task<bool> ReturnOrderAsync(int orderId, IReadOnlyList<ReturnInspection> inspections, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var returned = await db.RentalOrders
                .Where(order => order.Id == orderId && order.Status == RentalOrderStatus.Active)
                .ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, RentalOrderStatus.Returned), cancellationToken);
            if (returned == 0)
            {
                return false;
            }

            var unitsByItem = await db.RentalOrderItems
                .Where(item => item.OrderId == orderId)
                .ToDictionaryAsync(item => item.Id, item => item.UnitId, cancellationToken);
            var orderItemIds = unitsByItem.Keys.Order().ToList();
            var inspectedItemIds = inspections.Select(inspection => inspection.OrderItemId).Order().ToList();
            if (!orderItemIds.SequenceEqual(inspectedItemIds))
            {
                return false;
            }

            var now = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(DateTime.Today);
            foreach (var inspection in inspections)
            {
                inspection.InspectedAt = now;
                db.ReturnInspections.Add(inspection);
                var unitId = unitsByItem[inspection.OrderItemId];
                if (inspection.IsDamaged && !await db.MaintenanceRecords.AnyAsync(record => record.UnitId == unitId && record.EndDate == null, cancellationToken))
                {
                    db.MaintenanceRecords.Add(new MaintenanceRecord
                    {
                        UnitId = unitId,
                        StartDate = today,
                        Description = inspection.Notes ?? DefaultDamageDescription
                    });
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        });
}
