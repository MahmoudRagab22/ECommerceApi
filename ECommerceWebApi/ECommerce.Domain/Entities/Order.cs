using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities
{
    public sealed class Order
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Navigation Property
        public ApplicationUser User { get; set; } = default!;
        public Payment? Payment { get; set; } 
        public Shipment? Shipment { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); 
    }
}
