using Core;
using Core.Reports;
using Tests.Fakes;
using Xunit;

namespace Tests.Reports;

public sealed class ReportServiceTests
{
    private static ReportService CreateService(bool isAdmin = true) => new(new FakeReportRepository(), new FakeUserAccess(isAdmin));

    [Fact]
    public async Task RentalsByModel_ReturnsRows()
    {
        var rows = await CreateService().GetRentalsByModelAsync(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

        Assert.Equal([new RentalsByModelRow("HRX 476", "Kosiarki", 7)], rows);
    }

    [Fact]
    public async Task RentalsByModel_WithReversedPeriod_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetRentalsByModelAsync(new DateOnly(2026, 12, 31), new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public async Task Reports_AsCustomer_Throw()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => CreateService(isAdmin: false).GetMonthlyRevenueAsync(2026));
    }

    [Fact]
    public async Task MonthlyRevenue_WithInvalidYear_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => CreateService().GetMonthlyRevenueAsync(1999));
    }

    [Fact]
    public async Task ExportMonthlyRevenue_ReturnsCsvWithAllMonths()
    {
        var csv = await CreateService().ExportMonthlyRevenueCsvAsync(2026);

        Assert.Equal(3, csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Contains("12;2;330;150", csv);
    }
}
