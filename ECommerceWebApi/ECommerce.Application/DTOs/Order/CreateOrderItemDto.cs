namespace ECommerce.Application.DTOs.Order
{
    public sealed class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }

        public int Quantity { get; set; }
    }
}
