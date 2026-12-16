namespace Core.Maintenance;

public sealed record MaintenanceDto(int Id, int UnitId, string ModelName, DateOnly StartDate, string Description);
