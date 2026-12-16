using Data.Entities;

namespace Core.Orders;

internal static class RentalPricing
{
    public static int RentalDays(DateOnly startDate, DateOnly endDate) => endDate.DayNumber - startDate.DayNumber + 1;

    public static decimal TotalPrice(RentalOrder order)
        => order.Items.Sum(item => item.DailyRate) * RentalDays(order.StartDate, order.EndDate);
}
