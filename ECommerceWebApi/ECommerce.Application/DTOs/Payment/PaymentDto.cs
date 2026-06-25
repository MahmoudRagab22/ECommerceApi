namespace ECommerce.Application.Dto
{
    public sealed class PaymentDto
    {
        public Guid Id { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
