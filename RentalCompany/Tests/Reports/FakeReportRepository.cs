using Data.Reports;

namespace Tests.Reports;

internal sealed class FakeReportRepository : IReportRepository
{
    public Task<IReadOnlyList<ModelRentalCount>> GetRentalsByModelAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<ModelRentalCount>>([new ModelRentalCount("HRX 476", "Kosiarki", 7)]);

    public Task<IReadOnlyList<MonthlyRevenue>> GetMonthlyRevenueAsync(int year, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<MonthlyRevenue>>([new MonthlyRevenue(11, 4, 960m, 0m), new MonthlyRevenue(12, 2, 330m, 150m)]);
}
