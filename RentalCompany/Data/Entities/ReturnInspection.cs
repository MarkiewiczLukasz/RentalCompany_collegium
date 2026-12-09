using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(OrderItemId), IsUnique = true)]
internal sealed class ReturnInspection
{
    public int Id { get; set; }

    public DateTime InspectedAt { get; set; }

    public bool IsDamaged { get; set; }

    [Precision(10, 2)]
    public decimal DamageCharge { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int OrderItemId { get; set; }

    public RentalOrderItem OrderItem { get; set; } = null!;
}
