using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.RepositoryInterfaces
{
    public interface ICartItemRepository : IRepository<CartItem>
    {
        Task<CartItem?> GetWithCartAsync(Guid id); 
    }
}
