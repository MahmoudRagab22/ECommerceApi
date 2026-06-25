namespace ECommerce.Application.DTOs.Cart
{
    public sealed class CartDto
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public IEnumerable<CartItemDto> Items { get; set; } 
    }
}
