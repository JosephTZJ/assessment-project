using FluentAssertions;
using FluentValidation.TestHelper;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Validators;

namespace PropertyValuation.Tests.Validators;

public class UpdateStatusValidatorTests
{
    private readonly UpdateStatusValidator _validator = new();

    [Theory]
    [InlineData("Submitted")]
    [InlineData("InProgress")]
    public async Task Should_Pass_When_Status_Is_Valid_Non_Draft(string status)
    {
        var dto = new UpdateStatusDto { Status = status };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public async Task Should_Fail_When_Status_Is_Draft()
    {
        var dto = new UpdateStatusDto { Status = "Draft" };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Status)
              .WithErrorMessage("Cannot transition to Draft status.");
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Should_Fail_When_Status_Is_Empty(string? status)
    {
        var dto = new UpdateStatusDto { Status = status! };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("Completed")]
    [InlineData("Cancelled")]
    public async Task Should_Fail_When_Status_Is_Not_A_Valid_Enum(string status)
    {
        var dto = new UpdateStatusDto { Status = status };

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Status)
              .WithErrorMessage("Status must be 'Submitted' or 'InProgress'.");
    }
}
