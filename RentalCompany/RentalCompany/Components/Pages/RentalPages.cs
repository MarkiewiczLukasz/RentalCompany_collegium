namespace RentalCompany.Components.Pages;

// Usługi zwracają tylko stronę wyników. Zbierz wszystkie strony dla liczników i sortowania.
internal static class RentalPages
{
    internal static async Task<IReadOnlyList<T>> ReadAsync<T>(
        Func<int, int, CancellationToken, Task<IReadOnlyList<T>>> fetch,
        CancellationToken token)
    {
        const int size = 100;
        var rows = new List<T>();
        for (var page = 1; ; page++)
        {
            token.ThrowIfCancellationRequested();
            var batch = await fetch(page, size, token);
            rows.AddRange(batch);
            if (batch.Count < size) return rows;
        }
    }
}
