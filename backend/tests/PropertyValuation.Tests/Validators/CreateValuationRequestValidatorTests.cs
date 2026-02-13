using FluentAssertions;
using FluentValidation.TestHelper;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Validators;

namespace PropertyValuation.Tests.Validators;

public class CreateValuationRequestValidatorTests
{
    private readonly CreateValuationRequestValidator _validator = new();

    private static CreateValuationRequestDto ValidDto() => new()
    {
        PropertyAddress = "123 Main Street",
        PropertyTypeId = 1,
        RequestedValue = 500_000m,
        Remarks = "Test remarks"
    };

    [Fact]
    public async Task Should_Pass_When_All_Fields_Are_Valid()
    {
        var result = await _validator.TestValidateAsync(ValidDto());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Should_Fail_When_PropertyAddress_Is_Empty(string? address)
    {
        var dto = ValidDto();
        dto.PropertyAddress = address!;

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.PropertyAddress);
    }

    [Fact]
    public async Task Should_Fail_When_PropertyAddress_Exceeds_200_Characters()
    {
        var dto = ValidDto();
        dto.PropertyAddress = new string('A', 201);

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.PropertyAddress)
              .WithErrorMessage("Property address must not exceed 200 characters.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task Should_Fail_When_PropertyTypeId_Is_Not_Positive(int propertyTypeId)
    {
        var dto = ValidDto();
        dto.PropertyTypeId = propertyTypeId;

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.PropertyTypeId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-999.99)]
    public async Task Should_Fail_When_RequestedValue_Is_Not_Greater_Than_Zero(decimal value)
    {
        var dto = ValidDto();
        dto.RequestedValue = value;

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.RequestedValue);
    }

    [Fact]
    public async Task Should_Fail_When_Remarks_Exceeds_500_Characters()
    {
        var dto = ValidDto();
        dto.Remarks = new string('A', 501);

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldHaveValidationErrorFor(x => x.Remarks)
              .WithErrorMessage("Remarks must not exceed 500 characters.");
    }

    [Fact]
    public async Task Should_Pass_When_Remarks_Is_Null()
    {
        var dto = ValidDto();
        dto.Remarks = null;

        var result = await _validator.TestValidateAsync(dto);
        result.ShouldNotHaveValidationErrorFor(x => x.Remarks);
    }
}
