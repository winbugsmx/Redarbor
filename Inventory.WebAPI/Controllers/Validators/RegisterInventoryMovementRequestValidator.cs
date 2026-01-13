using FluentValidation;
using Inventory.WebAPI.Controllers.Dtos;

namespace Inventory.WebAPI.Controllers.Validators
{
    public class RegisterInventoryMovementRequestValidator : AbstractValidator<RegisterInventoryMovementRequest>
    {
        public RegisterInventoryMovementRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");
            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
            RuleFor(x => x.Reference)
                .MaximumLength(200).WithMessage("Reference must not exceed 200 characters.");
            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters.");
            RuleFor(x => x.MovementDateUtc)
                .NotEmpty().WithMessage("MovementDateUtc is required.");
        }
    }
}


