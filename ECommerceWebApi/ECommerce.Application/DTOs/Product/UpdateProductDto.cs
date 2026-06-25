using Microsoft.AspNetCore.Http;

namespace ECommerce.Application.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Guid CategoryId { get; set; }
        public string? Description { get; set; }
        public int QuantityInStock { get; set; }
        public IFormFile? Image { get; set; }

    }
}
