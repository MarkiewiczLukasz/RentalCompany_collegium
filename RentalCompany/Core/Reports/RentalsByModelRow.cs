namespace Core.Reports;

public sealed record RentalsByModelRow(
    [property: ReportColumn("Model", 1)] string ModelName,
    [property: ReportColumn("Kategoria", 2)] string CategoryName,
    [property: ReportColumn("Liczba wypożyczeń", 3)] int RentalCount);
