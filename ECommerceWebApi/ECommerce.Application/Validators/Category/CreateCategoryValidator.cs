using ECommerce.Application.DTOs.Category;

namespace ECommerce.Application.Validators.Category
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(c => c.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithName("Product Name")
                .WithMessage("{PropertyName} can't be null or empty.")
                .Length(3, 150)
                .WithMessage("{PropertyName} should be between {MinLength} and {MaxLength}.")
                .Matches(@"^[A-Za-z ]+$")
                .WithMessage("{PropertyName} should only contain alphabeets or space");

        }
    }
}
