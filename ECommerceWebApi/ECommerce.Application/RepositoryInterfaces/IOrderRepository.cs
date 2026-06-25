
namespace ECommerce.Application.RepositoryInterfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IReadOnlyList<Order>> GetOrdersByUserAsync(string userId);
        Task<Order?> GetOrderWithItemsAsync(Guid orderId);
    }
}
