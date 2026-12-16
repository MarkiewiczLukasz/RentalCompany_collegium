using Core.Authentication;
using Data.Catalog;

namespace Core.Catalog;

internal sealed class CatalogService(ICatalogRepository catalog, IUserAccess userAccess) : ICatalogService
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await userAccess.RequireUserAsync(cancellationToken);
        var categories = await catalog.GetCategoriesAsync(cancellationToken);
        return categories.Select(category => new CategoryDto(category.Id, category.Name)).ToList();
    }

    public async Task AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var cleanName = Guard.RequiredText(name, 100, "Nazwa kategorii musi mieć od 1 do 100 znaków.");
        if (!await catalog.AddCategoryAsync(cleanName, cancellationToken))
        {
            throw new BusinessRuleException("Kategoria o tej nazwie już istnieje.");
        }
    }

    public async Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default)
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
        return models.Select(model => new EquipmentModelDto(model.Id, model.Name, model.Manufacturer, model.DailyRate,
            model.Description, model.IsArchived, model.CategoryId, model.Category.Name)).ToList();
    }

    public async Task AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var cleanName = Guard.RequiredText(name, 150, "Nazwa modelu musi mieć od 1 do 150 znaków.");
        var cleanManufacturer = Guard.RequiredText(manufacturer, 100, "Nazwa producenta musi mieć od 1 do 100 znaków.");
        var cleanDescription = Guard.OptionalText(description, 2000, "Opis może mieć najwyżej 2000 znaków.");
        Guard.Money(dailyRate, 0.01m, "Cena za dzień musi wynosić od 0,01 do 100 000 zł i mieć najwyżej 2 miejsca po przecinku.");

        if (!await catalog.AddModelAsync(cleanName, cleanManufacturer, dailyRate, cleanDescription, categoryId, cancellationToken))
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

    public async Task<IReadOnlyList<EquipmentUnitDto>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var units = await catalog.GetUnitsAsync(modelId, cancellationToken);
        return units.Select(unit => new EquipmentUnitDto(unit.Id, unit.PurchaseDate, unit.IsArchived)).ToList();
    }

    public async Task AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (purchaseDate > BusinessDate.Today)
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
            throw new BusinessRuleException("Egzemplarz nie istnieje, jest wypożyczony albo ma zaplanowane wypożyczenia.");
        }
    }
}
