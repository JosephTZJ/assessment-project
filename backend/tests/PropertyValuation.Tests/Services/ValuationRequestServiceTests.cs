using AutoMapper;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Exceptions;
using PropertyValuation.Application.Mapping;
using PropertyValuation.Application.Services;
using PropertyValuation.Domain.Entities;
using PropertyValuation.Domain.Enums;
using PropertyValuation.Domain.Interfaces;

namespace PropertyValuation.Tests.Services;

public class ValuationRequestServiceTests
{
    private readonly Mock<IValuationRequestRepository> _requestRepoMock;
    private readonly Mock<IPropertyTypeRepository> _propertyTypeRepoMock;
    private readonly IMapper _mapper;
    private readonly ValuationRequestService _service;

    public ValuationRequestServiceTests()
    {
        _requestRepoMock = new Mock<IValuationRequestRepository>();
        _propertyTypeRepoMock = new Mock<IPropertyTypeRepository>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        // Use real validators for integration-style testing
        var createValidator = new Application.Validators.CreateValuationRequestValidator();
        var updateValidator = new Application.Validators.UpdateStatusValidator();

        _service = new ValuationRequestService(
            _requestRepoMock.Object,
            _propertyTypeRepoMock.Object,
            _mapper,
            createValidator,
            updateValidator);
    }

    #region Create Tests

    [Fact]
    public async Task Create_Should_Succeed_With_Active_PropertyType()
    {
        var dto = new CreateValuationRequestDto
        {
            PropertyAddress = "123 Main St",
            PropertyTypeId = 1,
            RequestedValue = 500_000m
        };

        _propertyTypeRepoMock.Setup(r => r.ExistsAndIsActiveAsync(1)).ReturnsAsync(true);
        _requestRepoMock.Setup(r => r.CreateAsync(It.IsAny<ValuationRequest>()))
            .ReturnsAsync((ValuationRequest vr) =>
            {
                vr.Id = 1;
                vr.PropertyType = new PropertyType { Id = 1, Name = "Residential", Code = "RES", IsActive = true };
                return vr;
            });

        var result = await _service.CreateAsync(dto);

        result.Id.Should().Be(1);
        result.Status.Should().Be("Draft");
        result.PropertyTypeName.Should().Be("Residential");
        result.PropertyAddress.Should().Be("123 Main St");
    }

    [Fact]
    public async Task Create_Should_Throw_When_PropertyType_Is_Inactive()
    {
        var dto = new CreateValuationRequestDto
        {
            PropertyAddress = "123 Main St",
            PropertyTypeId = 99,
            RequestedValue = 500_000m
        };

        _propertyTypeRepoMock.Setup(r => r.ExistsAndIsActiveAsync(99)).ReturnsAsync(false);

        var act = () => _service.CreateAsync(dto);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*does not exist or is inactive*");
    }

    [Fact]
    public async Task Create_Should_Throw_When_PropertyType_Does_Not_Exist()
    {
        var dto = new CreateValuationRequestDto
        {
            PropertyAddress = "123 Main St",
            PropertyTypeId = 999,
            RequestedValue = 500_000m
        };

        _propertyTypeRepoMock.Setup(r => r.ExistsAndIsActiveAsync(999)).ReturnsAsync(false);

        var act = () => _service.CreateAsync(dto);

        await act.Should().ThrowAsync<BusinessRuleException>();
    }

    #endregion

    #region Status Transition Tests

    [Fact]
    public async Task UpdateStatus_Should_Succeed_Draft_To_Submitted()
    {
        var entity = CreateEntity(ValuationStatus.Draft);
        _requestRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

        var result = await _service.UpdateStatusAsync(1, new UpdateStatusDto { Status = "Submitted" });

        result.Status.Should().Be("Submitted");
        _requestRepoMock.Verify(r => r.UpdateAsync(It.IsAny<ValuationRequest>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatus_Should_Succeed_Submitted_To_InProgress()
    {
        var entity = CreateEntity(ValuationStatus.Submitted);
        _requestRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

        var result = await _service.UpdateStatusAsync(1, new UpdateStatusDto { Status = "InProgress" });

        result.Status.Should().Be("InProgress");
    }

    [Fact]
    public async Task UpdateStatus_Should_Fail_Submitted_To_Draft()
    {
        // This is caught by the UpdateStatusValidator (NotBeDraft rule)
        var act = () => _service.UpdateStatusAsync(1, new UpdateStatusDto { Status = "Draft" });

        await act.Should().ThrowAsync<AppValidationException>();
    }

    [Fact]
    public async Task UpdateStatus_Should_Fail_Draft_To_InProgress()
    {
        var entity = CreateEntity(ValuationStatus.Draft);
        _requestRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

        var act = () => _service.UpdateStatusAsync(1, new UpdateStatusDto { Status = "InProgress" });

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Invalid status transition*");
    }

    [Fact]
    public async Task UpdateStatus_Should_Fail_InProgress_To_Submitted()
    {
        var entity = CreateEntity(ValuationStatus.InProgress);
        _requestRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(entity);

        var act = () => _service.UpdateStatusAsync(1, new UpdateStatusDto { Status = "Submitted" });

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Invalid status transition*");
    }

    [Fact]
    public async Task UpdateStatus_Should_Throw_NotFound_When_Id_Invalid()
    {
        _requestRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((ValuationRequest?)null);

        var act = () => _service.UpdateStatusAsync(999, new UpdateStatusDto { Status = "Submitted" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    #endregion

    private static ValuationRequest CreateEntity(ValuationStatus status) => new()
    {
        Id = 1,
        PropertyAddress = "123 Main St",
        PropertyTypeId = 1,
        RequestedValue = 500_000m,
        Status = status,
        RequestDate = DateTime.UtcNow,
        PropertyType = new PropertyType { Id = 1, Name = "Residential", Code = "RES", IsActive = true }
    };
}
