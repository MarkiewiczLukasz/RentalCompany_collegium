namespace Core.Maintenance;

public interface IMaintenanceService
{
    Task<IReadOnlyList<MaintenanceDto>> GetOpenAsync(CancellationToken cancellationToken = default);
    Task StartAsync(int unitId, string description, CancellationToken cancellationToken = default);
    Task FinishAsync(int recordId, CancellationToken cancellationToken = default);
}
