using ECommerce.Application.DTOs.Auth;

namespace ECommerce.Application.Validators.Auth
{
    public class LoginValidator : AbstractValidator<UserLoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .EmailAddress()
                .WithMessage("{PropertyName} should be in a proper email format")
                .MaximumLength(254)
                .WithMessage("{PropertyName} shouldn't exceed 254 characters");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .MinimumLength(8)
                .MaximumLength(100)
                .WithMessage("{PropertyName} should be between 8 and 100 characters");
        }
    }
}
