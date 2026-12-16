using Core;
using Core.Domain;
using Xunit;

namespace Tests.Domain;

public sealed class RentalPeriodTests
{
    [Fact]
    public void Constructor_WithEndBeforeStart_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => new RentalPeriod(new DateOnly(2026, 12, 12), new DateOnly(2026, 12, 10)));
    }

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(10, 12, 3)]
    public void Days_CountsBothEnds(int startDay, int endDay, int expected)
    {
        Assert.Equal(expected, new RentalPeriod(new DateOnly(2026, 12, startDay), new DateOnly(2026, 12, endDay)).Days);
    }

    [Theory]
    [InlineData(8, 10, true)]
    [InlineData(12, 14, true)]
    [InlineData(13, 15, false)]
    [InlineData(5, 9, false)]
    public void Overlaps_DetectsSharedDays(int startDay, int endDay, bool expected)
    {
        var booked = new RentalPeriod(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 12));

        Assert.Equal(expected, booked.Overlaps(new RentalPeriod(new DateOnly(2026, 12, startDay), new DateOnly(2026, 12, endDay))));
    }
}
