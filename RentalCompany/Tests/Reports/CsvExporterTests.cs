using Core.Reports;
using Xunit;

namespace Tests.Reports;

public sealed class CsvExporterTests
{
    [Fact]
    public void Export_WritesHeadersInAttributeOrder()
    {
        var csv = CsvExporter<RentalsByModelRow>.Export([new RentalsByModelRow("HRX 476", "Kosiarki", 5)]);

        Assert.Equal("Model;Kategoria;Liczba wypożyczeń\r\nHRX 476;Kosiarki;5\r\n", csv.ReplaceLineEndings("\r\n"));
    }

    [Fact]
    public void Export_WorksForSecondReportType()
    {
        var csv = CsvExporter<MonthlyRevenueRow>.Export([new MonthlyRevenueRow(12, 3, 1250.5m, 150m)]);

        Assert.StartsWith("Miesiąc;Liczba płatności;Wpływy z wypożyczeń (zł);Opłaty za szkody (zł)", csv);
        Assert.Contains("12;3;1250,5;150", csv);
    }

    [Fact]
    public void Export_QuotesSeparatorsAndQuotes()
    {
        var csv = CsvExporter<RentalsByModelRow>.Export([new RentalsByModelRow("Model \"Pro\"; 2", "Kosiarki", 1)]);

        Assert.Contains("\"Model \"\"Pro\"\"; 2\";Kosiarki;1", csv);
    }

    [Fact]
    public void Export_ProtectsAgainstFormulaInjection()
    {
        var csv = CsvExporter<RentalsByModelRow>.Export([new RentalsByModelRow("=SUM(A1)", "Kosiarki", 1)]);

        Assert.Contains("'=SUM(A1);Kosiarki;1", csv);
    }
}
