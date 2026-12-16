using Data.Entities;
using Data.Maintenance;

namespace Tests.Maintenance;

internal sealed class FakeMaintenanceRepository : IMaintenanceRepository
{
    public bool Result { get; set; } = true;

    public string? StartedDescription { get; private set; }

    public Task<IReadOnlyList<MaintenanceRecord>> GetOpenAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<MaintenanceRecord>>(
        [
            new MaintenanceRecord
            {
                Id = 3,
                UnitId = 5,
                StartDate = new DateOnly(2026, 12, 1),
                Description = "Wymiana noża",
                Unit = new EquipmentUnit { Id = 5, Model = new EquipmentModel { Name = "HRX 476" } }
            }
        ]);

    public Task<bool> StartAsync(int unitId, string description, CancellationToken cancellationToken = default)
    {
        StartedDescription = description;
        return Task.FromResult(Result);
    }

    public Task<bool> FinishAsync(int recordId, CancellationToken cancellationToken = default)
        => Task.FromResult(Result);
}
