using ECommerce.Application.DTOs.Cart;

namespace ECommerce.Application.Validators.Cart
{
    public class AddCartItemValidator : AbstractValidator<AddCartItemDto>
    {
        public AddCartItemValidator()
        {
            RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("ProductId is required.");


            RuleFor(x => x.Quantity)
                .InclusiveBetween(1, 50)
                .WithMessage("Quantity must be between 1 and 50.");
        }
    }
}
