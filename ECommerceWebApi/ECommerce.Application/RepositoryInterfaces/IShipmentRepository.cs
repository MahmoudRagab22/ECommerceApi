namespace ECommerce.Application.RepositoryInterfaces
{
    public interface IShipmentRepository : IRepository<Shipment>
    {
        Task<Shipment?> GetByOrderIdAsync(Guid orderId);
        Task<Shipment?> GetWithOrderAsync(Guid orderId);
        Task<Shipment?> GetWithOrderAsyncByShipmentId(Guid shipmentId);
    }
}
