using ECommerce.Application.Dto;

namespace ECommerce.Application.Validators.Payment
{
    public class CreatePaymentValidator : AbstractValidator<CreatePaymentDto>
    {
        public CreatePaymentValidator()
        {
            RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("OrderId is required");

            RuleFor(x => x.PaymentMethod)
            .IsInEnum()
            .WithMessage("Invalid payment method");

        }
    }
}
