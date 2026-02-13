namespace PropertyValuation.Application.Exceptions;

/// <summary>
/// Thrown when FluentValidation rules fail. Carries structured validation errors.
/// </summary>
public class AppValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public AppValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
