using Data.Entities;

namespace Tests.Fakes;

internal static class TestOrders
{
    public static RentalOrder Create(DateOnly startDate, DateOnly endDate, RentalOrderStatus status = RentalOrderStatus.Pending,
        int customerId = 1, params decimal[] dailyRates)
        => new()
        {
            Id = 5,
            StartDate = startDate,
            EndDate = endDate,
            Status = status,
            CustomerId = customerId,
            Customer = new CustomerProfile { Id = customerId, FirstName = "Jan", LastName = "Kowalski" },
            Items = dailyRates.Select((rate, index) => new RentalOrderItem
            {
                Id = index + 1,
                UnitId = index + 1,
                DailyRate = rate,
                Unit = new EquipmentUnit { Id = index + 1, Model = new EquipmentModel { Name = $"Model {index + 1}" } }
            }).ToList()
        };
}
