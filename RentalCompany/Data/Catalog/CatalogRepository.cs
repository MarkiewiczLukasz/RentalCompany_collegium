using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Catalog;

internal sealed class CatalogRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), ICatalogRepository
{
    public async Task<IReadOnlyList<EquipmentCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.EquipmentCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken));

    public Task<bool> AddCategoryAsync(string name, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            if (await db.EquipmentCategories.AnyAsync(category => category.Name == name, cancellationToken))
            {
                return false;
            }

            db.EquipmentCategories.Add(new EquipmentCategory { Name = name });
            await db.SaveChangesAsync(cancellationToken);
            return true;
        });

    public async Task<IReadOnlyList<EquipmentModel>> GetModelsAsync(bool includeArchived, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.EquipmentModels
            .AsNoTracking()
            .Include(model => model.Category)
            .Where(model => includeArchived || !model.IsArchived)
            .OrderBy(model => model.Name)
            .ToListAsync(cancellationToken));

    public Task<bool> AddModelAsync(string name, string manufacturer, decimal dailyRate, string? description, int categoryId,
        CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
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
        });

    public async Task<bool> ArchiveModelAsync(int modelId, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.EquipmentModels
            .Where(model => model.Id == modelId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(model => model.IsArchived, true), cancellationToken)) > 0;

    public async Task<IReadOnlyList<EquipmentUnit>> GetUnitsAsync(int modelId, CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.EquipmentUnits
            .AsNoTracking()
            .Where(unit => unit.ModelId == modelId)
            .OrderBy(unit => unit.Id)
            .ToListAsync(cancellationToken));

    public Task<bool> AddUnitAsync(int modelId, DateOnly purchaseDate, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            if (!await db.EquipmentModels.AnyAsync(model => model.Id == modelId && !model.IsArchived, cancellationToken))
            {
                return false;
            }

            db.EquipmentUnits.Add(new EquipmentUnit { ModelId = modelId, PurchaseDate = purchaseDate });
            await db.SaveChangesAsync(cancellationToken);
            return true;
        });

    public async Task<bool> ArchiveUnitAsync(int unitId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var updated = await UseDbAsync(db => db.EquipmentUnits
            .Where(unit => unit.Id == unitId && !db.RentalOrderItems.Any(item => item.UnitId == unit.Id
                && (item.Order.Status == RentalOrderStatus.Active
                    || (item.Order.Status == RentalOrderStatus.Pending && item.Order.EndDate >= today))))
            .ExecuteUpdateAsync(setters => setters.SetProperty(unit => unit.IsArchived, true), cancellationToken));
        return updated > 0;
    }
}
