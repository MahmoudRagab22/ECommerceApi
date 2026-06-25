using ECommerce.Application.DTOs.Auth;

namespace ECommerce.Application.Validators.Auth
{
    public class AddRoleToUserValidator : AbstractValidator<AddUserToRoleRequest>
    {
        public AddRoleToUserValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty");

            RuleFor(x => x.Role)
                .NotEmpty()
                .WithMessage("{PropertyName} can't be null or empty");
        }
    }
}
