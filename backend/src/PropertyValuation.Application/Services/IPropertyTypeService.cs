using PropertyValuation.Application.DTOs;

namespace PropertyValuation.Application.Services;

public interface IPropertyTypeService
{
    Task<IReadOnlyList<PropertyTypeDto>> GetAllActiveAsync();
}
