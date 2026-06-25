namespace ECommerce.Application.RepositoryInterfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetCartByUserIdAsync(string userId);
    }
}
