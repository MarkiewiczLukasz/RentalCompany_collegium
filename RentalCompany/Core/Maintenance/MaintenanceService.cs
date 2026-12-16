using Core.Authentication;
using Data.Maintenance;

namespace Core.Maintenance;

internal sealed class MaintenanceService(IMaintenanceRepository maintenance, IUserAccess userAccess) : IMaintenanceService
{
    public async Task<IReadOnlyList<MaintenanceDto>> GetOpenAsync(CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var records = await maintenance.GetOpenAsync(cancellationToken);
        return records.Select(record => new MaintenanceDto(record.Id, record.UnitId, record.Unit.Model.Name, record.StartDate,
            record.Description)).ToList();
    }

    public async Task StartAsync(int unitId, string description, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        var cleanDescription = Guard.RequiredText(description, 500, "Opis naprawy musi mieć od 1 do 500 znaków.");
        if (!await DataErrors.TranslateAsync(() => maintenance.StartAsync(unitId, cleanDescription, cancellationToken)))
        {
            throw new BusinessRuleException("Egzemplarz nie istnieje, jest zarchiwizowany albo już jest w naprawie.");
        }
    }

    public async Task FinishAsync(int recordId, CancellationToken cancellationToken = default)
    {
        await userAccess.RequireAdminAsync(cancellationToken);
        if (!await DataErrors.TranslateAsync(() => maintenance.FinishAsync(recordId, cancellationToken)))
        {
            throw new BusinessRuleException("Ta naprawa nie istnieje albo została już zakończona.");
        }
    }
}
