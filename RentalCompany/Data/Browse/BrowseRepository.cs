using Data.Catalog;
using Data.Entities;
using Data.Orders;
using Data.Persistence;
using Data.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Browse;

internal sealed class BrowseRepository(IServiceScopeFactory scopes) : Repository(scopes), IBrowseRepository
{
    private static async Task<Batch<T>> Page<T>(IQueryable<T> query, int skip, int take, CancellationToken ct)
    {
        int count = await query.CountAsync(ct);
        var rows = await query.Skip(skip).Take(take).ToListAsync(ct);
        return new(rows, count);
    }

    public Task<Batch<EquipmentModel>> ModelsAsync(string? term, int? category, bool archived, int sort,
        int skip, int take, CancellationToken ct) => UseDbAsync(db =>
    {
        var query = CatalogRepository.FilterModels(db, term, category, archived);
        var sorted = sort switch
        {
            1 => query.OrderBy(x => x.DailyRate).ThenBy(x => x.Name),
            2 => query.OrderByDescending(x => x.DailyRate).ThenBy(x => x.Name),
            _ => query.OrderBy(x => x.Name)
        };
        return Page(sorted.ThenBy(x => x.Id), skip, take, ct);
    });

    public Task<OrderBatch> OrdersAsync(string? owner, RentalOrderStatus? status, int skip, int take, CancellationToken ct)
        => UseDbAsync<OrderBatch>(async db =>
        {
            var query = OrderRepository.OrdersWithDetails(db);
            if (owner != null) query = query.Where(o => o.Customer.UserId == owner);
            // Liczniki dotyczą wszystkich zamówień tego użytkownika, niezależnie od strony.
            var counts = await query.GroupBy(o => o.Status).Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, ct);
            if (status.HasValue) query = query.Where(o => o.Status == status.Value);
            var rows = await query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
                .Skip(skip).Take(take).ToListAsync(ct);
            return new(rows, counts);
        });

    public Task<Dictionary<int, int>> AvailabilityAsync(int[] ids, DateOnly from, DateOnly to, CancellationToken ct)
        => UseDbAsync(db => OrderRepository.AvailableUnits(db, from, to)
            .Where(u => ids.Contains(u.ModelId)).GroupBy(u => u.ModelId)
            .Select(g => new { Id = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Id, x => x.Count, ct));

    public Task<Batch<UnitRow>> UnitsAsync(int model, int skip, int take, CancellationToken ct)
        => UseDbAsync(db => Page(db.EquipmentUnits.Where(u => u.ModelId == model).OrderBy(u => u.Id)
            .Select(u => new UnitRow(u.Id, u.PurchaseDate, u.IsArchived,
                db.MaintenanceRecords.Any(m => m.UnitId == u.Id && m.EndDate == null))), skip, take, ct));

    public Task<Batch<MaintenanceRecord>> RepairsAsync(int skip, int take, CancellationToken ct)
        => UseDbAsync(db => Page(db.MaintenanceRecords.AsNoTracking().Include(r => r.Unit).ThenInclude(u => u.Model)
            .Where(r => r.EndDate == null).OrderBy(r => r.StartDate).ThenBy(r => r.Id), skip, take, ct));

    public Task<List<Conflict>> ConflictsAsync(int[] ids, DateOnly today, CancellationToken ct)
        => UseDbAsync(db => db.RentalOrderItems.Where(i => ids.Contains(i.UnitId)
                && (i.Order.Status == RentalOrderStatus.Active ||
                    (i.Order.Status == RentalOrderStatus.Pending && i.Order.EndDate >= today)))
            .OrderBy(i => i.Order.StartDate).ThenBy(i => i.OrderId)
            .Select(i => new Conflict(i.UnitId, i.OrderId, i.Order.StartDate, i.Order.EndDate)).ToListAsync(ct));

    public Task<Batch<ModelRentalCount>> ReportAsync(DateOnly from, DateOnly to, int skip, int take, CancellationToken ct)
        => UseDbAsync(db => Page(ReportRepository.Rentals(db, from, to), skip, take, ct));
}
