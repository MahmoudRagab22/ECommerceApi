namespace ECommerce.Application.DTOs.Order
{
    public sealed class OrderDto
    {
        public Guid Id { get; set; }
        public decimal TotalPrice { get; set; }
        public IEnumerable<OrderItemDto> Items { get; set; }
    }
}
