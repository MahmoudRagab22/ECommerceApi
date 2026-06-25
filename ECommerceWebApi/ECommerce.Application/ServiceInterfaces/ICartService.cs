using ECommerce.Application.DTOs.Cart;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartByUserIdAsync(string userId);
        Task AddItemAsync(string userId, AddCartItemDto addCartItemDto);
        Task RemoveItemAsync(string userId, Guid cartItemId);
        Task ClearCartAsync(string userId);
    }
}
