namespace Data.Reports;

public sealed record MonthlyRevenue(int Month, int PaymentCount, decimal PaymentsTotal, decimal DamageChargesTotal);
