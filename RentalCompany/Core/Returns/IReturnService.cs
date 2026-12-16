namespace Core.Returns;

public interface IReturnService
{
    Task ReturnOrderAsync(int orderId, IReadOnlyList<ReturnItemDto> items, CancellationToken cancellationToken = default);
}
