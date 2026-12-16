namespace Core.Reports;

public interface IReportService
{
    Task<IReadOnlyList<RentalsByModelRow>> GetRentalsByModelAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MonthlyRevenueRow>> GetMonthlyRevenueAsync(int year, CancellationToken cancellationToken = default);
    Task<string> ExportRentalsByModelCsvAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<string> ExportMonthlyRevenueCsvAsync(int year, CancellationToken cancellationToken = default);
}
