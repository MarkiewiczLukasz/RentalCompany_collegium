namespace Core.Domain;

internal readonly record struct RentalPeriod
{
    public RentalPeriod(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            throw new BusinessRuleException("Data końca nie może być wcześniejsza niż data początku.");
        }

        Start = start;
        End = end;
    }

    public DateOnly Start { get; }

    public DateOnly End { get; }

    public int Days => End.DayNumber - Start.DayNumber + 1;

    public bool Overlaps(RentalPeriod other) => Start <= other.End && other.Start <= End;
}
