using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Maintenance;

internal sealed class MaintenanceRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), IMaintenanceRepository
{
    public async Task<IReadOnlyList<MaintenanceRecord>> GetOpenAsync(CancellationToken cancellationToken = default)
        => await UseDbAsync(db => db.MaintenanceRecords
            .AsNoTracking()
            .Include(record => record.Unit).ThenInclude(unit => unit.Model)
            .Where(record => record.EndDate == null)
            .OrderBy(record => record.StartDate)
            .ToListAsync(cancellationToken));

    public Task<bool> StartAsync(int unitId, string description, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            var canStart = await db.EquipmentUnits.AnyAsync(unit => unit.Id == unitId && !unit.IsArchived, cancellationToken)
                && !await db.MaintenanceRecords.AnyAsync(record => record.UnitId == unitId && record.EndDate == null, cancellationToken);
            if (!canStart)
            {
                return false;
            }

            db.MaintenanceRecords.Add(new MaintenanceRecord
            {
                UnitId = unitId,
                StartDate = DateOnly.FromDateTime(DateTime.Today),
                Description = description
            });
            await db.SaveChangesAsync(cancellationToken);
            return true;
        });

    public async Task<bool> FinishAsync(int recordId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var updated = await UseDbAsync(db => db.MaintenanceRecords
            .Where(record => record.Id == recordId && record.EndDate == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(record => record.EndDate, today), cancellationToken));
        return updated > 0;
    }
}
