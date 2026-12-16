using Data.Entities;

namespace Data.Catalog;

public interface ICatalogRepository
{
    Task<IReadOnlyList<EquipmentCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentModel>> GetModelsAsync(string? search, int? categoryId, bool includeArchived, int skip, int take,
        CancellationToken cancellationToken = default);
    Task<bool> AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default);
    Task<bool> UpdateModelAsync(int modelId, string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default);
    Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default);
    Task<bool> DeleteModelAsync(int modelId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentUnit>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default);
    Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default);
    Task<bool> UpdateUnitAsync(int unitId, DateOnly purchaseDate, CancellationToken cancellationToken = default);
    Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default);
    Task<bool> DeleteUnitAsync(int unitId, CancellationToken cancellationToken = default);
}
