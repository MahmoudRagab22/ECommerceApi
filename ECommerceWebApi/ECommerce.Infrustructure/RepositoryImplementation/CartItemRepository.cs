namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class CartItemRepository : Repository<CartItem>, ICartItemRepository
    {
        private readonly ECommerceDbContext _db;
        public CartItemRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<CartItem?> GetWithCartAsync(Guid id)
        {
            return await _db.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci => ci.Id == id);
        }
    }
}
