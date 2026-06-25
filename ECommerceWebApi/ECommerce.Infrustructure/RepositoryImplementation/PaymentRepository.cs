namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        private readonly ECommerceDbContext _db;

        public PaymentRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Payment?> GetByOrderIdAsync(Guid orderId)
        {
            return await _db.Payments
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }
        public async Task<Payment?> GetWithOrderAsync(Guid paymentId)
        {
            return await _db.Payments
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }
        public async Task<Payment?> GetByOrderIdWithOrderAsync(Guid orderId)
        {
            return await _db.Payments
                .Include(p => p.Order)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        } 
    }
}
