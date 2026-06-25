using ECommerce.Application.DTOs.Order;

namespace ECommerce.Application.Validators.Order
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderValidator()
        {

            RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("Address is required and must not exceed 200 characters");

            RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("City is required");

            RuleFor(x => x.Country)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Country is required");

            RuleFor(x => x.PaymentMethod)
            .IsInEnum()
            .WithMessage("Invalid payment method");


        }
    }
}
