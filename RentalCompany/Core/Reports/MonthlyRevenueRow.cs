namespace Core.Reports;

public sealed record MonthlyRevenueRow(
    [property: ReportColumn("Miesiąc", 1)] int Month,
    [property: ReportColumn("Liczba płatności", 2)] int PaymentCount,
    [property: ReportColumn("Wpływy z wypożyczeń (zł)", 3)] decimal PaymentsTotal,
    [property: ReportColumn("Opłaty za szkody (zł)", 4)] decimal DamageChargesTotal);
