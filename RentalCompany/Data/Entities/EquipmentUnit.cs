using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(InventoryNumber), IsUnique = true)]
internal sealed class EquipmentUnit
{
    public int Id { get; set; }

    [MaxLength(20)]
    public string InventoryNumber { get; set; } = string.Empty;

    public DateOnly PurchaseDate { get; set; }

    public bool IsArchived { get; set; }

    public int ModelId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EquipmentModel Model { get; set; } = null!;
}
