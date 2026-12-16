namespace Core.Payments;

public interface IPaymentService
{
    Task<PaymentResultDto> PayAsync(int orderId, CancellationToken cancellationToken = default);
}
