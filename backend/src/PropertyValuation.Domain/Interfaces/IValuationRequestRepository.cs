using PropertyValuation.Domain.Entities;

namespace PropertyValuation.Domain.Interfaces;

public interface IValuationRequestRepository
{
    Task<IReadOnlyList<ValuationRequest>> GetAllAsync();
    Task<ValuationRequest?> GetByIdAsync(int id);
    Task<ValuationRequest> CreateAsync(ValuationRequest entity);
    Task UpdateAsync(ValuationRequest entity);
}
