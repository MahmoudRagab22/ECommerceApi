using ECommerce.Application.DTOs.Shipment;

namespace ECommerce.Application.Validators.Shipment
{
    public class CreateShipmentValidator : AbstractValidator<CreateShipmentDto>
    {
        public CreateShipmentValidator()
        {
            RuleFor(x => x.OrderId)
            .NotEmpty()
            .WithMessage("OrderId is required");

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


        }
    }
}
