using Core.Domain;
using Xunit;

namespace Tests.Domain;

public sealed class ChargeRuleTests
{
    private static readonly ChargeContext Context = new(
        new RentalPeriod(new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 22)),
        [new Money(80m), new Money(30m)],
        [new Money(150m)]);

    [Fact]
    public void RentalFeeRule_MultipliesDailyRatesByDays()
    {
        Assert.Equal(new Money(330m), new RentalFeeRule().Calculate(Context));
    }

    [Fact]
    public void DamageFeeRule_SumsDamageCharges()
    {
        Assert.Equal(new Money(150m), new DamageFeeRule().Calculate(Context));
    }

    [Fact]
    public void Rules_UsedThroughBaseType_GiveDifferentResults()
    {
        ChargeRule[] rules = [new RentalFeeRule(), new DamageFeeRule()];

        var results = rules.Select(rule => (rule.Name, rule.Calculate(Context))).ToList();

        Assert.Equal([("Wypożyczenie", new Money(330m)), ("Szkody", new Money(150m))], results);
    }
}
