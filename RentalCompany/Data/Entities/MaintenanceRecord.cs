using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

internal sealed class MaintenanceRecord
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public int UnitId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EquipmentUnit Unit { get; set; } = null!;
}
