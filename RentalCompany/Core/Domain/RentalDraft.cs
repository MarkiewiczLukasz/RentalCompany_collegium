namespace Core.Domain;

internal sealed class RentalDraft
{
    public const int MaxRentalDays = 30;
    public const int MaxUnits = 10;

    private readonly List<RentalDraftLine> lines = [];

    public RentalDraft(RentalPeriod period, DateOnly today)
    {
        EnsureValidPeriod(period, today);
        Period = period;
    }

    public RentalPeriod Period { get; }

    public IReadOnlyList<RentalDraftLine> Lines => lines.AsReadOnly();

    public int TotalUnits => lines.Sum(line => line.Quantity);

    public static void EnsureValidPeriod(RentalPeriod period, DateOnly today)
    {
        if (period.Start < today)
        {
            throw new BusinessRuleException("Wypożyczenie nie może zaczynać się w przeszłości.");
        }

        if (period.Days > MaxRentalDays)
        {
            throw new BusinessRuleException($"Wypożyczenie może trwać najwyżej {MaxRentalDays} dni.");
        }
    }

    public void AddLine(int modelId, int quantity)
    {
        if (quantity < 1)
        {
            throw new BusinessRuleException("Ilość sprzętu musi być większa od 0.");
        }

        if (lines.Any(line => line.ModelId == modelId))
        {
            throw new BusinessRuleException("Każdy model może wystąpić w zamówieniu tylko raz.");
        }

        if (TotalUnits + quantity > MaxUnits)
        {
            throw new BusinessRuleException($"Jedno zamówienie może mieć najwyżej {MaxUnits} sztuk sprzętu.");
        }

        lines.Add(new RentalDraftLine(modelId, quantity));
    }

    public void RemoveLine(int modelId) => lines.RemoveAll(line => line.ModelId == modelId);

    public IReadOnlyList<RentalDraftLine> Confirm()
    {
        if (lines.Count == 0)
        {
            throw new BusinessRuleException("Wybierz co najmniej jeden sprzęt.");
        }

        return Lines;
    }
}
