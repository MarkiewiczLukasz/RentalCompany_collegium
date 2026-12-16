using Data.Orders;

namespace Core.Orders;

internal static class CustomerLookup
{
    public static async Task<int> RequireCustomerIdAsync(this IOrderRepository orders, string userId, CancellationToken cancellationToken)
        => await orders.GetCustomerIdAsync(userId, cancellationToken)
            ?? throw new BusinessRuleException("Twoje konto nie ma profilu klienta.");
}
