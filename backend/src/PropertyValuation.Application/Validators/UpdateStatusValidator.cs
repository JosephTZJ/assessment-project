using FluentValidation;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Domain.Enums;

namespace PropertyValuation.Application.Validators;

public class UpdateStatusValidator : AbstractValidator<UpdateStatusDto>
{
    public UpdateStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required.")
            .Must(BeAValidStatus).WithMessage("Status must be 'Submitted' or 'InProgress'.")
            .Must(NotBeDraft).WithMessage("Cannot transition to Draft status.");
    }

    private static bool BeAValidStatus(string status)
    {
        return Enum.TryParse<ValuationStatus>(status, ignoreCase: true, out _);
    }

    private static bool NotBeDraft(string status)
    {
        if (!Enum.TryParse<ValuationStatus>(status, ignoreCase: true, out var parsed))
            return true; // Let BeAValidStatus handle invalid values

        return parsed != ValuationStatus.Draft;
    }
}
