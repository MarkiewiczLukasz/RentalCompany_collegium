namespace Data.Catalog;

public interface ICatalogRepository
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default);
    Task<bool> AddModelAsync(NewEquipmentModel model, CancellationToken cancellationToken = default);
    Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EquipmentUnitDto>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default);
    Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default);
    Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default);
}
