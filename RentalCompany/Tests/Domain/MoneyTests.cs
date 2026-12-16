using Core;
using Core.Domain;
using Xunit;

namespace Tests.Domain;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_WithNegativeAmount_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => new Money(-1m));
    }

    [Fact]
    public void Constructor_WithMoreThanTwoDecimals_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => new Money(10.555m));
    }

    [Fact]
    public void PlusOperator_AddsAmounts()
    {
        Assert.Equal(new Money(110m), new Money(80m) + new Money(30m));
    }

    [Fact]
    public void MultiplyOperator_MultipliesByDays()
    {
        Assert.Equal(new Money(240m), new Money(80m) * 3);
    }

    [Fact]
    public void Sum_AddsAllAmounts()
    {
        Assert.Equal(new Money(135.5m), Money.Sum([new Money(80m), new Money(30m), new Money(25.5m)]));
        Assert.Equal(Money.Zero, Money.Sum([]));
    }
}
