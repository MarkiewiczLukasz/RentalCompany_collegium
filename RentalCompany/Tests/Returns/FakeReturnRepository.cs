using Data.Entities;
using Data.Returns;

namespace Tests.Returns;

internal sealed class FakeReturnRepository : IReturnRepository
{
    public bool Result { get; set; } = true;

    public IReadOnlyList<ReturnInspection>? SavedInspections { get; private set; }

    public Task<bool> ReturnOrderAsync(int orderId, IReadOnlyList<ReturnInspection> inspections, CancellationToken cancellationToken = default)
    {
        SavedInspections = inspections;
        return Task.FromResult(Result);
    }
}
