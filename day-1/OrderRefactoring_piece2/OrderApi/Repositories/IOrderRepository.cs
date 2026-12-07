using OrderApi.Data;

namespace OrderApi.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetOpenOrderAsync(string customerName, CancellationToken cancellationToken);

    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<int> CountOrdersForCustomerAsync(string customerName, CancellationToken cancellationToken);

    Task<(int OrderCount, int LineCount)> GetCountsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Order>> GetRecentOrdersAsync(
        int count,
        CancellationToken cancellationToken);

    void Add(Order order);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
