using Core.Authentication;
using Data.Catalog;

namespace Core.Catalog;

internal sealed class CatalogService(ICatalogRepository catalog, IUserAccess userAccess) : ICatalogService
{
    public async Task<IReadOnlyList<CategoryInfo>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await userAccess.RequireUserAsync(cancellationToken);
        var categories = await catalog.GetCategoriesAsync(cancellationToken);
        return categories.Select(category => new CategoryInfo(category.Id, category.Name)).ToList();
    }

    public async Task AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
        {
            throw new BusinessRuleException("Nazwa kategorii musi mieć od 1 do 100 znaków.");
        }

        if (!await catalog.AddCategoryAsync(name.Trim(), cancellationToken))
        {
            throw new BusinessRuleException("Kategoria o tej nazwie już istnieje.");
        }
    }

    public async Task<IReadOnlyList<EquipmentModelInfo>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default)
    {
        if (includeArchived)
        {
            await userAccess.RequireAdminAsync(cancellationToken);
        }
        else
        {
            await userAccess.RequireUserAsync(cancellationToken);
        }

        var models = await catalog.GetModelsAsync(includeArchived, cancellationToken);
        return models.Select(model => new EquipmentModelInfo(model.Id, model.Name, model.Manufacturer, model.DailyRate,
            model.Description, model.IsArchived, model.CategoryId, model.CategoryName)).ToList();
    }

    public async Task AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
        {
            throw new BusinessRuleException("Nazwa modelu musi mieć od 1 do 150 znaków.");
        }

        if (string.IsNullOrWhiteSpace(manufacturer) || manufacturer.Trim().Length > 100)
        {
            throw new BusinessRuleException("Nazwa producenta musi mieć od 1 do 100 znaków.");
        }

        if (dailyRate <= 0 || dailyRate > 99_999_999.99m)
        {
            throw new BusinessRuleException("Cena za dzień musi być większa od 0.");
        }

        if (decimal.Round(dailyRate, 2) != dailyRate)
        {
            throw new BusinessRuleException("Cena może mieć najwyżej 2 miejsca po przecinku.");
        }

        var cleanDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        var model = new NewEquipmentModel(name.Trim(), manufacturer.Trim(), dailyRate, cleanDescription, categoryId);
        if (!await catalog.AddModelAsync(model, cancellationToken))
        {
            throw new BusinessRuleException("Wybrana kategoria nie istnieje.");
        }
    }

    public async Task ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await catalog.ArchiveModelAsync(modelId, cancellationToken))
        {
            throw new BusinessRuleException("Model nie istnieje.");
        }
    }

    public async Task<IReadOnlyList<EquipmentUnitInfo>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var units = await catalog.GetUnitsAsync(modelId, cancellationToken);
        return units.Select(unit => new EquipmentUnitInfo(unit.Id, unit.PurchaseDate, unit.IsArchived, unit.ModelId)).ToList();
    }

    public async Task AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (purchaseDate > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new BusinessRuleException("Data zakupu nie może być z przyszłości.");
        }

        if (!await catalog.AddUnitAsync(modelId, purchaseDate, cancellationToken))
        {
            throw new BusinessRuleException("Model nie istnieje lub jest zarchiwizowany.");
        }
    }

    public async Task ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await catalog.ArchiveUnitAsync(unitId, cancellationToken))
        {
            throw new BusinessRuleException("Egzemplarz nie istnieje.");
        }
    }
}
