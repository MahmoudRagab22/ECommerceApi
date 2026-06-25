namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        private readonly ECommerceDbContext _db;

        public CartRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _db.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
