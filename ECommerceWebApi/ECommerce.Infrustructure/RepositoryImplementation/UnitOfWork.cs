using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ECommerceDbContext _db;

        public ICategoryRepository Categories { get; }
        public IProductRepository Products { get; }
        public ICartRepository Carts { get; }
        public ICartItemRepository CartItems { get; }
        public IOrderRepository Orders { get; }
        public IOrderItemRepository OrderItems { get; }
        public IPaymentRepository Payments { get; }
        public IShipmentRepository Shipments { get; }


        public UnitOfWork(
            ECommerceDbContext db,
            ICategoryRepository categoryRepository,
            IProductRepository productRepository,
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            IPaymentRepository paymentRepository,
            IShipmentRepository shipmentRepository)
        {
            _db = db;

            Categories = categoryRepository;

            Products = productRepository;

            Carts = cartRepository;

            CartItems = cartItemRepository;

            Orders = orderRepository;

            OrderItems = orderItemRepository;

            Payments = paymentRepository;

            Shipments = shipmentRepository;
        }


        public async Task<int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _db.Database.BeginTransactionAsync();
        }
    }
}
