using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

internal sealed class EquipmentUnit
{
    public int Id { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public bool IsArchived { get; set; }

    public int ModelId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EquipmentModel Model { get; set; } = null!;
}
