namespace Data.Payments;

public interface IPaymentRepository
{
    Task<bool> RecordPaymentAsync(int orderId, decimal amount, bool approved, CancellationToken cancellationToken = default);
}
