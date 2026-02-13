using FluentValidation;
using PropertyValuation.Application.DTOs;

namespace PropertyValuation.Application.Validators;

public class CreateValuationRequestValidator : AbstractValidator<CreateValuationRequestDto>
{
    public CreateValuationRequestValidator()
    {
        RuleFor(x => x.PropertyAddress)
            .NotEmpty().WithMessage("Property address is required.")
            .MaximumLength(200).WithMessage("Property address must not exceed 200 characters.");

        RuleFor(x => x.PropertyTypeId)
            .GreaterThan(0).WithMessage("Property type is required.");

        RuleFor(x => x.RequestedValue)
            .GreaterThan(0).WithMessage("Requested value must be greater than 0.");

        RuleFor(x => x.Remarks)
            .MaximumLength(500).WithMessage("Remarks must not exceed 500 characters.")
            .When(x => x.Remarks is not null);
    }
}
