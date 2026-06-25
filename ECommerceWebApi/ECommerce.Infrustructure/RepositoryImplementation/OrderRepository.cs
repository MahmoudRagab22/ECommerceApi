namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        private readonly ECommerceDbContext _db;

        public OrderRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<IReadOnlyList<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _db.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithItemsAsync(Guid orderId)
        {
            return await _db.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
    }
}
