using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

internal sealed class EquipmentModel
{
    public int Id { get; set; }

    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Manufacturer { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal DailyRate { get; set; }

    public string? Description { get; set; }

    public bool IsArchived { get; set; }

    public int CategoryId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EquipmentCategory Category { get; set; } = null!;
}
