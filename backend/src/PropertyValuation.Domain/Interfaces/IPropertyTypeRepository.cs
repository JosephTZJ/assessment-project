using PropertyValuation.Domain.Entities;

namespace PropertyValuation.Domain.Interfaces;

public interface IPropertyTypeRepository
{
    Task<IReadOnlyList<PropertyType>> GetAllActiveAsync();
    Task<PropertyType?> GetByIdAsync(int id);
    Task<bool> ExistsAndIsActiveAsync(int id);
}
