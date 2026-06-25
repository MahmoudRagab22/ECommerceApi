
namespace ECommerce.Domain.Entities
{
    public sealed class OrderItem
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }

        public Order Order { get; set; } = default!;
        public Product Product { get; set; } = default!;


    }
}
