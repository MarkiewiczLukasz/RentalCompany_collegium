using Data.Catalog;
using Data.Entities;

namespace Tests.Catalog;

internal sealed class FakeCatalogRepository : ICatalogRepository
{
    public bool Result { get; set; } = true;

    public string? AddedCategoryName { get; private set; }

    public bool ModelAdded { get; private set; }

    public decimal AddedModelDailyRate { get; private set; }

    public string? AddedModelDescription { get; private set; }

    public bool IncludeArchivedRequested { get; private set; }

    public string? RequestedSearch { get; private set; }

    public int? RequestedCategoryId { get; private set; }

    public bool ModelUpdated { get; private set; }

    public Task<IReadOnlyList<EquipmentCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<EquipmentCategory>>([new EquipmentCategory { Id = 1, Name = "Kosiarki" }]);

    public Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        AddedCategoryName = name;
        return Task.FromResult(Result);
    }

    public Task<IReadOnlyList<EquipmentModel>> GetModelsAsync(string? search, int? categoryId, bool includeArchived, int skip, int take,
        CancellationToken cancellationToken = default)
    {
        IncludeArchivedRequested = includeArchived;
        RequestedSearch = search;
        RequestedCategoryId = categoryId;
        return Task.FromResult<IReadOnlyList<EquipmentModel>>([]);
    }

    public Task<bool> AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        ModelAdded = true;
        AddedModelDailyRate = dailyRate;
        AddedModelDescription = description;
        return Task.FromResult(Result);
    }

    public Task<bool> UpdateModelAsync(int modelId, string name, string manufacturer, decimal dailyRate, string? description,
        int categoryId, CancellationToken cancellationToken = default)
    {
        ModelUpdated = true;
        return Task.FromResult(Result);
    }

    public Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<bool> DeleteModelAsync(int modelId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<IReadOnlyList<EquipmentUnit>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<EquipmentUnit>>([]);

    public Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<bool> UpdateUnitAsync(int unitId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);

    public Task<bool> DeleteUnitAsync(int unitId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);
}
