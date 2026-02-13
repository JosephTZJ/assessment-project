using AutoMapper;
using FluentValidation;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Exceptions;
using PropertyValuation.Domain.Entities;
using PropertyValuation.Domain.Enums;
using PropertyValuation.Domain.Interfaces;

namespace PropertyValuation.Application.Services;

public class ValuationRequestService : IValuationRequestService
{
    private readonly IValuationRequestRepository _repository;
    private readonly IPropertyTypeRepository _propertyTypeRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateValuationRequestDto> _createValidator;
    private readonly IValidator<UpdateStatusDto> _updateStatusValidator;

    // Valid status transitions: each key can only transition to its value
    private static readonly Dictionary<ValuationStatus, ValuationStatus> ValidTransitions = new()
    {
        { ValuationStatus.Draft, ValuationStatus.Submitted },
        { ValuationStatus.Submitted, ValuationStatus.InProgress }
    };

    public ValuationRequestService(
        IValuationRequestRepository repository,
        IPropertyTypeRepository propertyTypeRepository,
        IMapper mapper,
        IValidator<CreateValuationRequestDto> createValidator,
        IValidator<UpdateStatusDto> updateStatusValidator)
    {
        _repository = repository;
        _propertyTypeRepository = propertyTypeRepository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateStatusValidator = updateStatusValidator;
    }

    public async Task<IReadOnlyList<ValuationRequestDto>> GetAllAsync()
    {
        var requests = await _repository.GetAllAsync();
        return _mapper.Map<IReadOnlyList<ValuationRequestDto>>(requests);
    }

    public async Task<ValuationRequestDto> GetByIdAsync(int id)
    {
        var request = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ValuationRequest), id);

        return _mapper.Map<ValuationRequestDto>(request);
    }

    public async Task<ValuationRequestDto> CreateAsync(CreateValuationRequestDto dto)
    {
        // 1. Run sync FluentValidation rules
        await ValidateAndThrow(_createValidator, dto);

        // 2. Async business rule: PropertyTypeId must reference an active type
        var propertyTypeExists = await _propertyTypeRepository.ExistsAndIsActiveAsync(dto.PropertyTypeId);
        if (!propertyTypeExists)
        {
            throw new BusinessRuleException(
                $"Property type with id '{dto.PropertyTypeId}' does not exist or is inactive.");
        }

        // 3. Map and set server-controlled fields
        var entity = _mapper.Map<ValuationRequest>(dto);
        entity.Status = ValuationStatus.Draft;
        entity.RequestDate = DateTime.UtcNow;

        var created = await _repository.CreateAsync(entity);
        return _mapper.Map<ValuationRequestDto>(created);
    }

    public async Task<ValuationRequestDto> UpdateStatusAsync(int id, UpdateStatusDto dto)
    {
        // 1. Run sync FluentValidation rules
        await ValidateAndThrow(_updateStatusValidator, dto);

        // 2. Fetch the existing request
        var request = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(ValuationRequest), id);

        // 3. Parse and validate transition
        var newStatus = Enum.Parse<ValuationStatus>(dto.Status, ignoreCase: true);
        ValidateStatusTransition(request.Status, newStatus);

        // 4. Apply and persist
        request.Status = newStatus;
        await _repository.UpdateAsync(request);

        return _mapper.Map<ValuationRequestDto>(request);
    }

    private static void ValidateStatusTransition(ValuationStatus current, ValuationStatus next)
    {
        if (!ValidTransitions.TryGetValue(current, out var allowed) || allowed != next)
        {
            throw new BusinessRuleException(
                $"Invalid status transition from '{current}' to '{next}'. " +
                $"Allowed transitions: Draft → Submitted → InProgress.");
        }
    }

    private static async Task ValidateAndThrow<T>(IValidator<T> validator, T instance)
    {
        var result = await validator.ValidateAsync(instance);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            throw new AppValidationException(errors);
        }
    }
}
