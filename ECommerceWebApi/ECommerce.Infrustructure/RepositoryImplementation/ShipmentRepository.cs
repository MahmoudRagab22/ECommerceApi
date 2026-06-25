namespace ECommerce.Infrustructure.RepositoryImplementation
{
    public class ShipmentRepository : Repository<Shipment>, IShipmentRepository
    {
        private readonly ECommerceDbContext _db;

        public ShipmentRepository(ECommerceDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<Shipment?> GetByOrderIdAsync(Guid orderId)
        {
            return await _db.Shipments
                .FirstOrDefaultAsync(s => s.OrderId == orderId);
        }
        public async Task<Shipment?> GetWithOrderAsync(Guid orderId)
        {
            return await _db.Shipments
                .Include(s => s.Order)
                .FirstOrDefaultAsync(s => s.OrderId == orderId);
        }

        public async Task<Shipment?> GetWithOrderAsyncByShipmentId(Guid shipmentId)
        {
            return await _db.Shipments
                .Include(s => s.Order)
                .FirstOrDefaultAsync(s => s.Id == shipmentId);
        }
    }
}
