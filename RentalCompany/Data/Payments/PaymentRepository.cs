using Data.Entities;
using Data.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Data.Payments;

internal sealed class PaymentRepository(IServiceScopeFactory scopeFactory) : Repository(scopeFactory), IPaymentRepository
{
    public Task<bool> RecordPaymentAsync(int orderId, decimal amount, bool approved, CancellationToken cancellationToken = default)
        => UseDbAsync(async db =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var pendingOrder = db.RentalOrders.Where(order => order.Id == orderId && order.Status == RentalOrderStatus.Pending);
            var orderIsPending = approved
                ? await pendingOrder.ExecuteUpdateAsync(setters => setters.SetProperty(order => order.Status, RentalOrderStatus.Active), cancellationToken) > 0
                : await pendingOrder.AnyAsync(cancellationToken);
            if (!orderIsPending)
            {
                return false;
            }

            db.Payments.Add(new Payment
            {
                OrderId = orderId,
                Amount = amount,
                Status = approved ? PaymentStatus.Succeeded : PaymentStatus.Declined,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        });
}
