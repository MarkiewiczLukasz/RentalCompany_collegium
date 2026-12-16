using Data.Entities;

namespace Data.Returns;

public interface IReturnRepository
{
    Task<bool> ReturnOrderAsync(int orderId, IReadOnlyList<ReturnInspection> inspections, CancellationToken cancellationToken = default);
}
