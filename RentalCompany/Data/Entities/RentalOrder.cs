using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

internal sealed class RentalOrder
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public RentalOrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CustomerId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public CustomerProfile Customer { get; set; } = null!;

    public List<RentalOrderItem> Items { get; set; } = [];
}
