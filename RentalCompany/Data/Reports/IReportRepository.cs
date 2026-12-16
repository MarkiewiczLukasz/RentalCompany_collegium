namespace Data.Reports;

public interface IReportRepository
{
    Task<IReadOnlyList<ModelRentalCount>> GetRentalsByModelAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MonthlyRevenue>> GetMonthlyRevenueAsync(int year, CancellationToken cancellationToken = default);
}
