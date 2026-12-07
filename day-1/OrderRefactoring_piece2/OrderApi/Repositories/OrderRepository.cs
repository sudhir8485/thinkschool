using Microsoft.EntityFrameworkCore;
using OrderApi.Data;

namespace OrderApi.Repositories;

public sealed class OrderRepository(OrderDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetOpenOrderAsync(
        string customerName,
        CancellationToken cancellationToken) =>
        dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(
                order => order.CustomerName == customerName && order.Status == "NEW",
                cancellationToken);

    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public Task<int> CountOrdersForCustomerAsync(
        string customerName,
        CancellationToken cancellationToken) =>
        dbContext.Orders.CountAsync(
            order => order.CustomerName == customerName,
            cancellationToken);

    public async Task<(int OrderCount, int LineCount)> GetCountsAsync(
        CancellationToken cancellationToken)
    {
        var orderCount = await dbContext.Orders.CountAsync(cancellationToken);
        var lineCount = await dbContext.OrderItems.CountAsync(cancellationToken);
        return (orderCount, lineCount);
    }

    public async Task<IReadOnlyList<Order>> GetRecentOrdersAsync(
        int count,
        CancellationToken cancellationToken) =>
        await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);

    public void Add(Order order) => dbContext.Orders.Add(order);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
