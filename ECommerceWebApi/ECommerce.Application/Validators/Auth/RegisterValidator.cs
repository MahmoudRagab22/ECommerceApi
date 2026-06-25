using ECommerce.Application.DTOs.Auth;

namespace ECommerce.Application.Validators.Auth
{
    public class RegisterValidator : AbstractValidator<UserRegisterDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .MaximumLength(50)
                .WithMessage("{PropertyName} shouldn't exceed 50 characters")
                .Matches(@"^[\p{L}\s'-]+$")
                .WithMessage("{PropertyName} contains invalid characters");

            RuleFor(x => x.LastName)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .MaximumLength(50)
                .WithMessage("{PropertyName} shouldn't exceed 50 characters")
                .Matches(@"^[\p{L}\s'-]+$")
                .WithMessage("{PropertyName} contains invalid characters");

            RuleFor(x => x.Username)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .MinimumLength(3)
                .MaximumLength(30)
                .WithMessage("{PropertyName} should be between 3 and 30 characters")
                .Matches(@"^[a-zA-Z0-9._-]+$")
                .WithMessage("{PropertyName} contains invalid characters");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .EmailAddress()
                .WithMessage("{PropertyName} should be in a proper email format")
                .MaximumLength(254);

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty")
                .MinimumLength(8)
                .MaximumLength(100)
                .WithMessage("{PropertyName} should be between 8 and 100 characters");
        }
    }
}
