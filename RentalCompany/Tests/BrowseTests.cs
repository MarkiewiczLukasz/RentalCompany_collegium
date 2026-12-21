using Core;
using Core.Orders;
using Data.Browse;
using Data.Entities;
using Data.Reports;
using Tests.Fakes;
using Xunit;

namespace Tests;

public sealed class BrowseTests
{
    private readonly Spy data = new();
    private BrowseService Service(bool admin = false) => new(data, new FakeUserAccess(admin));

    [Fact]
    public async Task UserCannotRequestAdministrativeLists()
    {
        var user = Service();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.OrdersAsync(true, null, 1, 12, default));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.ModelsAsync(null, null, true, 0, 0, 10, default));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.UnitsAsync(1, 1, 10, default));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.RepairsAsync(1, 20, default));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.ConflictsAsync([1], default));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => user.ReportAsync(default, default, 1, 25, default));
        Assert.Equal(0, data.Calls);
    }

    [Fact]
    public async Task OrdersAreScopedAndStatusCountsAreGlobalWithinScope()
    {
        var result = await Service().OrdersAsync(false, OrderStatus.Cancelled, 3, 12, default);
        Assert.Equal("user-1", data.Owner);
        Assert.Equal(RentalOrderStatus.Cancelled, data.Status);
        Assert.Equal((24,12), data.Range);
        Assert.Equal(1, data.Calls);
        Assert.Equal(42, result.Counts[OrderStatus.Active]);
        await Service(true).OrdersAsync(true, null, 1, 12, default);
        Assert.Null(data.Owner);
        Assert.Null(data.Status);
    }

    [Fact]
    public async Task VirtualScrollPassesOffsetAndSearchWithoutCollectingAllRows()
    {
        var result = await Service().ModelsAsync("  Bosch  ", 2, false, 1, 153, 14, default);
        Assert.Equal("Bosch", data.Term);
        Assert.Equal((153,14), data.Range);
        Assert.Equal(1980, result.Total);
        Assert.Equal(1, data.Calls);
    }

    [Fact]
    public async Task InvalidRangesAreRejectedBeforeQuery()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => Service().ModelsAsync(null, null, false, 0, -1, 20, default));
        await Assert.ThrowsAsync<BusinessRuleException>(() => Service().ModelsAsync(null, null, false, 0, 0, 101, default));
        await Assert.ThrowsAsync<BusinessRuleException>(() => Service().OrdersAsync(false, null, 0, 12, default));
        Assert.Equal(0, data.Calls);
    }

    [Fact]
    public async Task MissingAvailabilityMeansZeroAndDoesNotTriggerMoreQueries()
    {
        var from = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        var result = await Service().AvailabilityAsync([1, 2, 3], from, from, default);
        Assert.Equal(5, result[1]);
        Assert.Equal(0, result[2]);
        Assert.Equal(0, result[3]);
        Assert.Equal(1, data.Calls);
    }

    private sealed class Spy : IBrowseRepository
    {
        public int Calls;
        public (int, int) Range;
        public string? Owner, Term;
        public RentalOrderStatus? Status;

        public Task<OrderBatch> OrdersAsync(string? owner, RentalOrderStatus? status, int skip, int take, CancellationToken ct)
        {
            Calls++;
            Owner = owner;
            Status = status;
            Range = (skip, take);
            return Task.FromResult(new OrderBatch([], new() { [RentalOrderStatus.Active] = 42 }));
        }

        public Task<Batch<EquipmentModel>> ModelsAsync(string? term, int? category, bool archived, int sort, int skip, int take, CancellationToken ct)
        {
            Calls++;
            Term = term;
            Range = (skip, take);
            return Task.FromResult(new Batch<EquipmentModel>([], 1980));
        }

        public Task<Dictionary<int, int>> AvailabilityAsync(int[] ids, DateOnly from, DateOnly to, CancellationToken ct)
        {
            Calls++;
            return Task.FromResult(new Dictionary<int,int> { [1] = 5 });
        }

        public Task<Batch<UnitRow>> UnitsAsync(int model, int skip, int take, CancellationToken ct) => throw new NotSupportedException();
        public Task<Batch<MaintenanceRecord>> RepairsAsync(int skip, int take, CancellationToken ct) => throw new NotSupportedException();
        public Task<List<Conflict>> ConflictsAsync(int[] ids, DateOnly today, CancellationToken ct) => throw new NotSupportedException();
        public Task<Batch<ModelRentalCount>> ReportAsync(DateOnly from, DateOnly to, int skip, int take, CancellationToken ct) => throw new NotSupportedException();
    }
}
