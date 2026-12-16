namespace Core;

internal static class Guard
{
    public const decimal MaxMoney = 100_000m;

    public static string RequiredText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
        {
            throw new BusinessRuleException(message);
        }

        return value.Trim();
    }

    public static string? OptionalText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (value.Trim().Length > maxLength)
        {
            throw new BusinessRuleException(message);
        }

        return value.Trim();
    }

    public static void Money(decimal value, decimal minimum, string message)
    {
        if (value < minimum || value > MaxMoney || decimal.Round(value, 2) != value)
        {
            throw new BusinessRuleException(message);
        }
    }
}
