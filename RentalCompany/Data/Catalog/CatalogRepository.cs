using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Catalog;

internal sealed class CatalogRepository(IServiceScopeFactory scopeFactory) : ICatalogRepository
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await db.EquipmentCategories
            .OrderBy(category => category.Name)
            .Select(category => new CategoryDto(category.Id, category.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        if (await db.EquipmentCategories.AnyAsync(category => category.Name == name, cancellationToken))
        {
            return false;
        }

        db.EquipmentCategories.Add(new EquipmentCategory { Name = name });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<EquipmentModelDto>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await db.EquipmentModels
            .Where(model => includeArchived || !model.IsArchived)
            .OrderBy(model => model.Name)
            .Select(model => new EquipmentModelDto(model.Id, model.Name, model.Manufacturer, model.DailyRate, model.Description,
                model.IsArchived, model.CategoryId, model.Category.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        if (!await db.EquipmentCategories.AnyAsync(category => category.Id == categoryId, cancellationToken))
        {
            return false;
        }

        db.EquipmentModels.Add(new EquipmentModel
        {
            Name = name,
            Manufacturer = manufacturer,
            DailyRate = dailyRate,
            Description = description,
            CategoryId = categoryId
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        var updated = await db.EquipmentModels
            .Where(model => model.Id == modelId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(model => model.IsArchived, true), cancellationToken);
        return updated > 0;
    }

    public async Task<IReadOnlyList<EquipmentUnitDto>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        return await db.EquipmentUnits
            .Where(unit => unit.ModelId == modelId)
            .OrderBy(unit => unit.Id)
            .Select(unit => new EquipmentUnitDto(unit.Id, unit.PurchaseDate, unit.IsArchived))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        if (!await db.EquipmentModels.AnyAsync(model => model.Id == modelId && !model.IsArchived, cancellationToken))
        {
            return false;
        }

        db.EquipmentUnits.Add(new EquipmentUnit { ModelId = modelId, PurchaseDate = purchaseDate });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
        var updated = await db.EquipmentUnits
            .Where(unit => unit.Id == unitId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(unit => unit.IsArchived, true), cancellationToken);
        return updated > 0;
    }
}
