using Data.Entities;

namespace Data.Maintenance;

public interface IMaintenanceRepository
{
    Task<IReadOnlyList<MaintenanceRecord>> GetOpenAsync(CancellationToken cancellationToken = default);
    Task<bool> StartAsync(int unitId, string description, CancellationToken cancellationToken = default);
    Task<bool> FinishAsync(int recordId, CancellationToken cancellationToken = default);
}
