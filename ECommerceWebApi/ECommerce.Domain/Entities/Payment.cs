

using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities
{
    public sealed class Payment
    {
        public Guid Id { get; set; }
        public PaymentMethod PaymentMethod { get; set; } 
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid OrderId { get; set; }

        public Order Order { get; set; } = default!;

    }
}
