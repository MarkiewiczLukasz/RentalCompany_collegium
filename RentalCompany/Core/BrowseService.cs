using Core.Authentication;
using Core.Catalog;
using Core.Domain;
using Core.Maintenance;
using Core.Orders;
using Core.Reports;
using Data.Browse;
using Data.Entities;

namespace Core;

public record PageResult<T>(IReadOnlyList<T> Rows, int Total);
public record Booking(int UnitId, int Id, DateOnly StartDate, DateOnly EndDate);
public record UnitView(int Id, DateOnly PurchaseDate, bool IsArchived, bool InRepair);
public record OrderResult(IReadOnlyList<OrderDto> Rows, Dictionary<OrderStatus, int> Counts);

// Metody tylko do odczytu. Operacje zapisu nadal realizują właściwe serwisy domenowe.
public interface IBrowseService
{
    Task<PageResult<EquipmentModelDto>> ModelsAsync(string? term, int? category, bool archived,
        int sort, int offset, int limit, CancellationToken ct);
    Task<OrderResult> OrdersAsync(bool showAll, OrderStatus? status, int page, int size, CancellationToken ct);
    Task<Dictionary<int, int>> AvailabilityAsync(int[] ids, DateOnly from, DateOnly to, CancellationToken ct);
    Task<PageResult<UnitView>> UnitsAsync(int model, int page, int size, CancellationToken ct);
    Task<PageResult<MaintenanceDto>> RepairsAsync(int page, int size, CancellationToken ct);
    Task<IReadOnlyList<Booking>> ConflictsAsync(int[] ids, CancellationToken ct);
    Task<PageResult<RentalsByModelRow>> ReportAsync(DateOnly from, DateOnly to, int page, int size, CancellationToken ct);
}

internal sealed class BrowseService(IBrowseRepository data, IUserAccess access) : IBrowseService
{
    public async Task<PageResult<EquipmentModelDto>> ModelsAsync(string? term, int? category, bool archived,
        int sort, int offset, int limit, CancellationToken ct)
    {
        if (archived) await access.RequireAdminAsync(ct);
        else await access.RequireUserAsync(ct);
        if (offset < 0 || sort is < 0 or > 2) throw new BusinessRuleException("Niepoprawny zakres lub kolejność.");
        Guard.Page(1, limit);
        var text = Guard.OptionalText(term, 100, "Wpisz maksymalnie 100 znaków.");
        var result = await data.ModelsAsync(text, category, archived, sort, offset, limit, ct);
        return new(result.Rows.Select(CatalogService.ToDto).ToList(), result.Total);
    }

    public async Task<OrderResult> OrdersAsync(bool showAll, OrderStatus? status, int page, int size, CancellationToken ct)
    {
        string? owner;
        if (showAll)
        {
            await access.RequireAdminAsync(ct);
            owner = null;
        }
        else
        {
            owner = (await access.RequireUserAsync(ct)).Id;
            if (string.IsNullOrEmpty(owner)) throw new UnauthorizedAccessException();
        }
        var (skip, take) = Guard.Page(page, size);
        var filter = status switch
        {
            null => (RentalOrderStatus?)null,
            OrderStatus.Active => RentalOrderStatus.Active,
            OrderStatus.Pending => RentalOrderStatus.Pending,
            OrderStatus.Returned => RentalOrderStatus.Returned,
            OrderStatus.Cancelled => RentalOrderStatus.Cancelled,
            _ => throw new BusinessRuleException("Nieznany status.")
        };
        var result = await data.OrdersAsync(owner, filter, skip, take, ct);
        return new(result.Rows.Select(OrderService.ToDto).ToList(),
            result.Counts.ToDictionary(x => OrderService.ToStatus(x.Key), x => x.Value));
    }

    public async Task<Dictionary<int, int>> AvailabilityAsync(int[] ids, DateOnly from, DateOnly to, CancellationToken ct)
    {
        await access.RequireUserAsync(ct);
        Guard.Page(1, ids.Length);
        RentalDraft.EnsureValidPeriod(new RentalPeriod(from, to), BusinessDate.Today);
        var counts = await data.AvailabilityAsync(ids, from, to, ct);
        return ids.Distinct().ToDictionary(id => id, id => counts.GetValueOrDefault(id));
    }

    public async Task<PageResult<UnitView>> UnitsAsync(int model, int page, int size, CancellationToken ct)
    {
        await access.RequireAdminAsync(ct);
        var (skip, take) = Guard.Page(page, size);
        var result = await data.UnitsAsync(model, skip, take, ct);
        return new(result.Rows.Select(u => new UnitView(u.Id, u.PurchaseDate, u.IsArchived, u.InRepair)).ToList(), result.Total);
    }

    public async Task<PageResult<MaintenanceDto>> RepairsAsync(int page, int size, CancellationToken ct)
    {
        await access.RequireAdminAsync(ct);
        var (skip, take) = Guard.Page(page, size);
        var result = await data.RepairsAsync(skip, take, ct);
        return new(result.Rows.Select(r => new MaintenanceDto(r.Id, r.UnitId, r.Unit.Model.Name, r.StartDate, r.Description)).ToList(), result.Total);
    }

    public async Task<IReadOnlyList<Booking>> ConflictsAsync(int[] ids, CancellationToken ct)
    {
        await access.RequireAdminAsync(ct);
        if (ids.Length == 0) return [];
        Guard.Page(1, ids.Length);
        var result = await data.ConflictsAsync(ids, BusinessDate.Today, ct);
        return result.Select(r => new Booking(r.UnitId, r.Id, r.StartDate, r.EndDate)).ToList();
    }

    public async Task<PageResult<RentalsByModelRow>> ReportAsync(DateOnly from, DateOnly to, int page, int size, CancellationToken ct)
    {
        await access.RequireAdminAsync(ct);
        var period = new RentalPeriod(from, to);
        var (skip, take) = Guard.Page(page, size);
        var result = await data.ReportAsync(period.Start, period.End, skip, take, ct);
        return new(result.Rows.Select(r => new RentalsByModelRow(r.ModelName, r.CategoryName, r.RentalCount)).ToList(), result.Total);
    }
}
