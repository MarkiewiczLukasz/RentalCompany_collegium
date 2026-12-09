using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

internal sealed class Payment
{
    public int Id { get; set; }

    [Precision(10, 2)]
    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public int OrderId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public RentalOrder Order { get; set; } = null!;
}
