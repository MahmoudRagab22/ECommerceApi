namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ECommerceDbContext db) : base(db)
        {
        }
    }
}
