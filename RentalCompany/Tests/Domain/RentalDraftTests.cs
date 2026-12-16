using Core;
using Core.Domain;
using Xunit;

namespace Tests.Domain;

public sealed class RentalDraftTests
{
    private static readonly DateOnly Today = new(2026, 12, 16);

    private static RentalDraft CreateDraft() => new(new RentalPeriod(Today, Today.AddDays(2)), Today);

    [Fact]
    public void Constructor_WithPastStart_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => new RentalDraft(new RentalPeriod(Today.AddDays(-1), Today), Today));
    }

    [Fact]
    public void Constructor_LongerThan30Days_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => new RentalDraft(new RentalPeriod(Today, Today.AddDays(30)), Today));
    }

    [Fact]
    public void AddLine_KeepsLinesAndCountsUnits()
    {
        var draft = CreateDraft();

        draft.AddLine(1, 2);
        draft.AddLine(2, 3);

        Assert.Equal(2, draft.Lines.Count);
        Assert.Equal(5, draft.TotalUnits);
    }

    [Fact]
    public void AddLine_SameModelTwice_Throws()
    {
        var draft = CreateDraft();
        draft.AddLine(1, 1);

        Assert.Throws<BusinessRuleException>(() => draft.AddLine(1, 1));
    }

    [Fact]
    public void AddLine_AboveUnitLimit_Throws()
    {
        var draft = CreateDraft();
        draft.AddLine(1, 6);

        Assert.Throws<BusinessRuleException>(() => draft.AddLine(2, 5));
    }

    [Fact]
    public void RemoveLine_RemovesModel()
    {
        var draft = CreateDraft();
        draft.AddLine(1, 1);
        draft.AddLine(2, 1);

        draft.RemoveLine(1);

        Assert.Equal([new RentalDraftLine(2, 1)], draft.Lines);
    }

    [Fact]
    public void Confirm_EmptyDraft_Throws()
    {
        Assert.Throws<BusinessRuleException>(() => CreateDraft().Confirm());
    }

    [Fact]
    public void Lines_CannotBeModifiedFromOutside()
    {
        var draft = CreateDraft();

        Assert.False(draft.Lines is List<RentalDraftLine>);
    }
}
