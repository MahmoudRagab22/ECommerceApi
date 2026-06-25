namespace ECommerce.Application.DTOs.Order
{
    public sealed class CreateOrderDto
    {
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public PaymentMethod PaymentMethod { get; set; }
    }
}
