using Core.Authentication;
using Core.Domain;
using Data.Reports;

namespace Core.Reports;

internal sealed class ReportService(IReportRepository reports, IUserAccess userAccess) : IReportService
{
    public async Task<IReadOnlyList<RentalsByModelRow>> GetRentalsByModelAsync(DateOnly from, DateOnly to,
        CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var period = new RentalPeriod(from, to);
        var rows = await reports.GetRentalsByModelAsync(period.Start, period.End, cancellationToken);
        return rows.Select(row => new RentalsByModelRow(row.ModelName, row.CategoryName, row.RentalCount)).ToList();
    }

    public async Task<IReadOnlyList<MonthlyRevenueRow>> GetMonthlyRevenueAsync(int year, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (year is < 2000 or > 2100)
        {
            throw new BusinessRuleException("Podaj rok od 2000 do 2100.");
        }

        var rows = await reports.GetMonthlyRevenueAsync(year, cancellationToken);
        return rows.Select(row => new MonthlyRevenueRow(row.Month, row.PaymentCount, row.PaymentsTotal, row.DamageChargesTotal)).ToList();
    }

    public async Task<string> ExportRentalsByModelCsvAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        => CsvExporter<RentalsByModelRow>.Export(await GetRentalsByModelAsync(from, to, cancellationToken));

    public async Task<string> ExportMonthlyRevenueCsvAsync(int year, CancellationToken cancellationToken = default)
        => CsvExporter<MonthlyRevenueRow>.Export(await GetMonthlyRevenueAsync(year, cancellationToken));
}
