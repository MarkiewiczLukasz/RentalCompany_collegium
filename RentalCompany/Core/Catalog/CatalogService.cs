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
        if (!await DataErrors.TranslateAsync(() => catalog.AddCategoryAsync(cleanName, cancellationToken)))
        {
            throw new BusinessRuleException("Kategoria o tej nazwie już istnieje.");
        }
    }

    public async Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(string? search = null, int? categoryId = null,
        bool includeArchived = false, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        if (includeArchived)
        {
            await userAccess.RequireAdminAsync(cancellationToken);
        }
        else
        {
            await userAccess.RequireUserAsync(cancellationToken);
        }

        var cleanSearch = Guard.OptionalText(search, 100, "Wyszukiwana fraza może mieć najwyżej 100 znaków.");
        var (skip, take) = Guard.Page(page, pageSize);
        var models = await catalog.GetModelsAsync(cleanSearch, categoryId, includeArchived, skip, take, cancellationToken);
        return models.Select(ToDto).ToList();
    }

    internal static EquipmentModelDto ToDto(Data.Entities.EquipmentModel model) =>
        new(model.Id, model.Name, model.Manufacturer, model.DailyRate, model.Description,
            model.IsArchived, model.CategoryId, model.Category.Name);

    public async Task AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var model = ValidateModel(name, manufacturer, dailyRate, description);
        if (!await DataErrors.TranslateAsync(() => catalog.AddModelAsync(model.Name, model.Manufacturer, dailyRate, model.Description,
                categoryId, cancellationToken)))
        {
            throw new BusinessRuleException("Wybrana kategoria nie istnieje.");
        }
    }

    public async Task UpdateModelAsync(int modelId, string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var model = ValidateModel(name, manufacturer, dailyRate, description);
        if (!await DataErrors.TranslateAsync(() => catalog.UpdateModelAsync(modelId, model.Name, model.Manufacturer, dailyRate,
                model.Description, categoryId, cancellationToken)))
        {
            throw new BusinessRuleException("Model albo wybrana kategoria nie istnieje.");
        }
    }

    public async Task ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await DataErrors.TranslateAsync(() => catalog.ArchiveModelAsync(modelId, cancellationToken)))
        {
            throw new BusinessRuleException("Model nie istnieje.");
        }
    }

    public async Task DeleteModelAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await DataErrors.TranslateAsync(() => catalog.DeleteModelAsync(modelId, cancellationToken)))
        {
            throw new BusinessRuleException("Nie można usunąć modelu, który nie istnieje albo ma egzemplarze. Używany model można zarchiwizować.");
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
        ValidatePurchaseDate(purchaseDate);
        if (!await DataErrors.TranslateAsync(() => catalog.AddUnitAsync(modelId, purchaseDate, cancellationToken)))
        {
            throw new BusinessRuleException("Model nie istnieje lub jest zarchiwizowany.");
        }
    }

    public async Task UpdateUnitAsync(int unitId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        ValidatePurchaseDate(purchaseDate);
        if (!await DataErrors.TranslateAsync(() => catalog.UpdateUnitAsync(unitId, purchaseDate, cancellationToken)))
        {
            throw new BusinessRuleException("Egzemplarz nie istnieje.");
        }
    }

    public async Task ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await DataErrors.TranslateAsync(() => catalog.ArchiveUnitAsync(unitId, cancellationToken)))
        {
            throw new BusinessRuleException("Egzemplarz nie istnieje, jest wypożyczony albo ma zaplanowane wypożyczenia.");
        }
    }

    public async Task DeleteUnitAsync(int unitId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await DataErrors.TranslateAsync(() => catalog.DeleteUnitAsync(unitId, cancellationToken)))
        {
            throw new BusinessRuleException("Nie można usunąć egzemplarza, który nie istnieje albo ma historię wypożyczeń lub napraw. Można go zarchiwizować.");
        }
    }

    private static (string Name, string Manufacturer, string? Description) ValidateModel(string name, string manufacturer,
        decimal dailyRate, string? description)
    {
        var cleanName = Guard.RequiredText(name, 150, "Nazwa modelu musi mieć od 1 do 150 znaków.");
        var cleanManufacturer = Guard.RequiredText(manufacturer, 100, "Nazwa producenta musi mieć od 1 do 100 znaków.");
        var cleanDescription = Guard.OptionalText(description, 2000, "Opis może mieć najwyżej 2000 znaków.");
        Guard.Money(dailyRate, 0.01m, "Cena za dzień musi wynosić od 0,01 do 100 000 zł i mieć najwyżej 2 miejsca po przecinku.");
        return (cleanName, cleanManufacturer, cleanDescription);
    }

    private static void ValidatePurchaseDate(DateOnly purchaseDate)
    {
        if (purchaseDate > BusinessDate.Today)
        {
            throw new BusinessRuleException("Data zakupu nie może być z przyszłości.");
        }
    }
}
