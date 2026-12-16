using Core.Domain;
using Data.Entities;

namespace Core.Orders;

internal static class OrderCharges
{
    private static readonly ChargeRule[] Rules = [new RentalFeeRule(), new DamageFeeRule()];

    public static IReadOnlyList<ChargeDto> Calculate(RentalOrder order)
    {
        var context = ContextFor(order);
        var charges = new List<ChargeDto>();
        foreach (var rule in Rules)
        {
            charges.Add(new ChargeDto(rule.Name, rule.Calculate(context).Amount));
        }

        return charges;
    }

    public static Money RentalFee(RentalOrder order)
    {
        return new RentalFeeRule().Calculate(ContextFor(order));
    }

    private static ChargeContext ContextFor(RentalOrder order)
    {
        var period = new RentalPeriod(order.StartDate, order.EndDate);
        var dailyRates = new List<Money>();
        var damageCharges = new List<Money>();
        foreach (var item in order.Items)
        {
            dailyRates.Add(new Money(item.DailyRate));
            if (item.Inspection is not null)
            {
                damageCharges.Add(new Money(item.Inspection.DamageCharge));
            }
        }

        return new ChargeContext(period, dailyRates, damageCharges);
    }
}
