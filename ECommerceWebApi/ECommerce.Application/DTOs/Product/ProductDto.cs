using ECommerce.Application.DTOs.Category;

namespace ECommerce.Application.DTOs.Product
{
    public sealed class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int QuantityInStock { get; set; }
        public string? Image { get; set; }
        public CategoryDto? Category{ get; set; }
    }
}
