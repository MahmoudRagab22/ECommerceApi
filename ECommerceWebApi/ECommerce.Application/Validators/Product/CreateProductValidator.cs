using ECommerce.Application.DTOs.Product;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Application.Validators.Product
{
    public class CreateProductValidator: AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            //Product Name
            RuleFor(p => p.Name)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithName("Product Name")
                .WithMessage("{PropertyName} can't be null or empty.")
                .Length(3, 150)
                .WithMessage("{PropertyName} should be between {MinLength} and {MaxLength}.")
                .Matches(@"^[A-Za-z0-9\s\-\_]+$")
                .WithMessage("{PropertyName} should only contain alphabets or space or digits");

            //Product Description
            RuleFor(p => p.Description)
                .MaximumLength(500)
                .WithName("Product Description")
                .WithMessage("{PropertyName} shouldn't exceed {MaxLength}.")
                .When(p => !string.IsNullOrEmpty(p.Description));

            //Product Price
            RuleFor(p => p.Price)
                .NotEmpty()
                .WithName("Product Price")
                .WithMessage("{PropertyName} can't be null or empty.")
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(1000)
                .WithMessage("{PropertyName} must be between 1 and 1000.");

            //Product Quantity
            RuleFor(p => p.QuantityInStock)
                .InclusiveBetween(1, 1000)
                .WithName("Product Quantity In Stock")
                .WithMessage("{PropertyName} must be between {from} and {to}.");

            //Product CategoryId
            RuleFor(p => p.CategoryId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty.");

            //Product Image
            RuleFor(p => p.Image)
                .Must(BeValidImage)
                .When(p => p.Image is not null)
                .WithMessage("Only jpg, jpeg, png images are allowed.")
                .Must(file => file.Length <= 2 * 1024 * 1024)
                .WithMessage("Image size must not exceed 2 MB")
                .When(p => p.Image is not null);
 

        }
        private bool BeValidImage(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };

            var extension = Path.GetExtension(file.FileName).ToLower();

            return allowedExtensions.Contains(extension);
        }
    }
}
