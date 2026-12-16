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
        var order = await orders.GetOrderAsync(orderId, cancellationToken);
        if (order is null || order.CustomerId != customerId)
        {
            throw new BusinessRuleException("Nie znaleziono zamówienia.");
        }

        if (order.Status != RentalOrderStatus.Pending)
        {
            throw new BusinessRuleException(NotPayableError);
        }

        if (order.StartDate < BusinessDate.Today)
        {
            throw new BusinessRuleException("Termin wypożyczenia już minął. Złóż nowe zamówienie.");
        }

        var amount = RentalPricing.TotalPrice(order);
        var approved = gateway.Authorize(amount);
        if (!await payments.RecordPaymentAsync(orderId, amount, approved, cancellationToken))
        {
            throw new BusinessRuleException(NotPayableError);
        }

        return new PaymentResultDto(approved, amount);
    }
}
