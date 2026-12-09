namespace Data.Catalog;

public sealed record EquipmentUnitDto(int Id, DateOnly PurchaseDate, bool IsArchived, int ModelId);
