using ECommerce.Application.DTOs.Order;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(string userId);
        Task<OrderDto> GetOrderAsync(Guid orderId, string userId);
        Task CreateOrderAsync(string userId, CreateOrderDto createOrderDto);
        Task CancelOrderAsync(Guid orderId, string userId);
    }
}
