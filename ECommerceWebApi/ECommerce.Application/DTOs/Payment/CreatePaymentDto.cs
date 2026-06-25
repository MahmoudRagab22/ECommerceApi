namespace ECommerce.Application.Dto
{
    public sealed class CreatePaymentDto
    {
        public Guid OrderId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
