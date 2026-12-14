namespace Core.Catalog;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default);
    Task AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId, CancellationToken cancellationToken = default);
    Task ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentUnitDto>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default);
    Task AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default);
    Task ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default);
}
