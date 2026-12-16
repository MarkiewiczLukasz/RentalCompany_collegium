using Data.Entities;
using Data.Orders;

namespace Core.Orders;

internal static class OrderLookup
{
    public static async Task<int> RequireCustomerIdAsync(this IOrderRepository orders, string userId, CancellationToken cancellationToken)
        => await orders.GetCustomerIdAsync(userId, cancellationToken)
            ?? throw new BusinessRuleException("Twoje konto nie ma profilu klienta.");

    public static async Task<RentalOrder> RequireOwnOrderAsync(this IOrderRepository orders, int orderId, int customerId,
        CancellationToken cancellationToken)
    {
        var order = await orders.GetOrderAsync(orderId, cancellationToken);
        if (order is null || order.CustomerId != customerId)
        {
            throw new BusinessRuleException("Nie znaleziono zamówienia.");
        }

        return order;
    }
}
