using Core.Authentication;
using Core.Orders;
using Data.Entities;
using Data.Orders;
using Data.Payments;

namespace Core.Payments;

internal sealed class PaymentService(IOrderRepository orders, IPaymentRepository payments, IPaymentGateway gateway, IUserAccess userAccess)
    : IPaymentService
{
    private const string NotPayableError = "To zamówienie zostało już opłacone albo anulowane.";

    public async Task<PaymentResultDto> PayAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var user = await userAccess.RequireUserAsync(cancellationToken);
        var customerId = await orders.RequireCustomerIdAsync(user.Id, cancellationToken);
        var order = await orders.RequireOwnOrderAsync(orderId, customerId, cancellationToken);
        if (order.Status != RentalOrderStatus.Pending)
        {
            throw new BusinessRuleException(NotPayableError);
        }

        if (order.StartDate < BusinessDate.Today)
        {
            throw new BusinessRuleException("Termin wypożyczenia już minął. Złóż nowe zamówienie.");
        }

        var amount = OrderCharges.RentalFee(order).Amount;
        var approved = gateway.Authorize(amount);
        if (!await DataErrors.TranslateAsync(() => payments.RecordPaymentAsync(orderId, amount, approved, cancellationToken)))
        {
            throw new BusinessRuleException(NotPayableError);
        }

        return new PaymentResultDto(approved, amount);
    }
}
