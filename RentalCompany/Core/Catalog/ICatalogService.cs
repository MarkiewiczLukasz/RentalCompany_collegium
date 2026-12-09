namespace Core.Catalog;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryInfo>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentModelInfo>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default);
    Task AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId, CancellationToken cancellationToken = default);
    Task ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentUnitInfo>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default);
    Task AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default);
    Task ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default);
}
