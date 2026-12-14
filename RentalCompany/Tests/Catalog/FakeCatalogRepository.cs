using Data.Catalog;

namespace Tests.Catalog;

internal sealed class FakeCatalogRepository : ICatalogRepository
{
    public bool Result { get; set; } = true;

    public string? AddedCategoryName { get; private set; }

    public bool ModelAdded { get; private set; }

    public decimal AddedModelDailyRate { get; private set; }

    public string? AddedModelDescription { get; private set; }

    public bool IncludeArchivedRequested { get; private set; }

    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<CategoryDto>>([new CategoryDto(1, "Kosiarki")]);

    public Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        AddedCategoryName = name;
        return Task.FromResult(Result);
    }

    public Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default)
    {
        IncludeArchivedRequested = includeArchived;
        return Task.FromResult<IReadOnlyList<EquipmentModelDto>>([]);
    }

    public Task<bool> AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        ModelAdded = true;
        AddedModelDailyRate = dailyRate;
        AddedModelDescription = description;
        return Task.FromResult(Result);
    }

    public Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<IReadOnlyList<EquipmentUnitDto>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<EquipmentUnitDto>>([]);

    public Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);
}
