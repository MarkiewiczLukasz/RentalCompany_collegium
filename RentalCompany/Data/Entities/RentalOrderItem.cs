using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(OrderId), nameof(UnitId), IsUnique = true)]
public sealed class RentalOrderItem
{
    public int Id { get; set; }

    [Precision(10, 2)]
    public decimal DailyRate { get; set; }

    public int OrderId { get; set; }

    public RentalOrder Order { get; set; } = null!;

    public int UnitId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EquipmentUnit Unit { get; set; } = null!;

    public ReturnInspection? Inspection { get; set; }
}
