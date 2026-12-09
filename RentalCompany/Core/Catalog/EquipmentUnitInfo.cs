namespace Core.Catalog;

public sealed record EquipmentUnitInfo(int Id, DateOnly PurchaseDate, bool IsArchived, int ModelId);
