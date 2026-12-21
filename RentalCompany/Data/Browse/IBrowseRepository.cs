using Data.Entities;
using Data.Reports;

namespace Data.Browse;

public record Batch<T>(IReadOnlyList<T> Rows, int Total);
public record Conflict(int UnitId, int Id, DateOnly StartDate, DateOnly EndDate);
public record UnitRow(int Id, DateOnly PurchaseDate, bool IsArchived, bool InRepair);
public record OrderBatch(IReadOnlyList<RentalOrder> Rows, Dictionary<RentalOrderStatus, int> Counts);

public interface IBrowseRepository
{
    Task<Batch<EquipmentModel>> ModelsAsync(string? term, int? category, bool archived, int sort, int skip, int take, CancellationToken ct);
    Task<OrderBatch> OrdersAsync(string? owner, RentalOrderStatus? status, int skip, int take, CancellationToken ct);
    Task<Dictionary<int, int>> AvailabilityAsync(int[] ids, DateOnly from, DateOnly to, CancellationToken ct);
    Task<Batch<UnitRow>> UnitsAsync(int model, int skip, int take, CancellationToken ct);
    Task<Batch<MaintenanceRecord>> RepairsAsync(int skip, int take, CancellationToken ct);
    Task<List<Conflict>> ConflictsAsync(int[] ids, DateOnly today, CancellationToken ct);
    Task<Batch<ModelRentalCount>> ReportAsync(DateOnly from, DateOnly to, int skip, int take, CancellationToken ct);
}
