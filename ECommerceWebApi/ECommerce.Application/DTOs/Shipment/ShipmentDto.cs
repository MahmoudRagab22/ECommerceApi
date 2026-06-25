namespace ECommerce.Application.DTOs.Shipment
{
    public sealed class ShipmentDto
    {
        public Guid Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public ShipmentStatus Status { get; set; }
    }
}
