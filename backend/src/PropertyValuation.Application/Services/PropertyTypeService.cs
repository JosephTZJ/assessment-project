using AutoMapper;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Domain.Interfaces;

namespace PropertyValuation.Application.Services;

public class PropertyTypeService : IPropertyTypeService
{
    private readonly IPropertyTypeRepository _repository;
    private readonly IMapper _mapper;

    public PropertyTypeService(IPropertyTypeRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PropertyTypeDto>> GetAllActiveAsync()
    {
        var propertyTypes = await _repository.GetAllActiveAsync();
        return _mapper.Map<IReadOnlyList<PropertyTypeDto>>(propertyTypes);
    }
}
