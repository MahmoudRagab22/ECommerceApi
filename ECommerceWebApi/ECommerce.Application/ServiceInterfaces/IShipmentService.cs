using ECommerce.Application.DTOs.Shipment;

namespace ECommerce.Application.ServiceInterfaces
{
    public interface IShipmentService
    {
        Task<ShipmentDto> GetShipmentByOrderIdAsync(Guid orderId, string userId);
        Task CreateShipmentAsync(CreateShipmentDto createShipmentDto);
        Task UpdateShipmentStatusAsync(Guid shipmentId, ShipmentStatus status);
    }
}
