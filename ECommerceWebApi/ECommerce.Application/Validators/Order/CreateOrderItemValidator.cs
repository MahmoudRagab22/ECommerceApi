using ECommerce.Application.DTOs.Order;

namespace ECommerce.Application.Validators.Order
{
    public class CreateOrderItemValidator : AbstractValidator<CreateOrderItemDto>
    {
        public CreateOrderItemValidator()
        {
            RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("ProductId is required");

            RuleFor(x => x.Quantity)
             .GreaterThan(0)
             .WithMessage("Quantity must be greater than 0");
        }
    }
}
