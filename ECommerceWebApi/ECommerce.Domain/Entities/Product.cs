
namespace ECommerce.Domain.Entities
{
    public sealed class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int QuantityInStock { get; set; }
        public string? Image { get; set; }
        public bool IsDeleted { get; set; } = false;

        public Guid CategoryId { get; set; } //FK

        public Category Category { get; set; } = default!; //Navigation Proprty

    }

}
