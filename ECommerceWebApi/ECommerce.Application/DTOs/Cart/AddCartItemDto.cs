namespace ECommerce.Application.DTOs.Cart
{
    public sealed class AddCartItemDto
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
