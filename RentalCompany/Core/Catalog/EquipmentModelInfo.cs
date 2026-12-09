namespace Core.Catalog;

public sealed record EquipmentModelInfo(int Id, string Name, string Manufacturer, decimal DailyRate, string? Description,
    bool IsArchived, int CategoryId, string CategoryName);
