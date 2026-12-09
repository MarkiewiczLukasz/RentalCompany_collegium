namespace Data.Catalog;

public sealed record NewEquipmentModel(string Name, string Manufacturer, decimal DailyRate, string? Description, int CategoryId);
