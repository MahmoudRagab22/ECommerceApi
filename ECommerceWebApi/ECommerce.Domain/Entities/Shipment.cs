using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities
{
    public sealed class Shipment
    {
        public Guid Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid OrderId { get; set; }

        public Order Order { get; set; } = default!;
    }
}
