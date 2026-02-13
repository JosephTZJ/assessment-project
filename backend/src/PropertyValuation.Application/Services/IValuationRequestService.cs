using PropertyValuation.Application.DTOs;

namespace PropertyValuation.Application.Services;

public interface IValuationRequestService
{
    Task<IReadOnlyList<ValuationRequestDto>> GetAllAsync();
    Task<ValuationRequestDto> GetByIdAsync(int id);
    Task<ValuationRequestDto> CreateAsync(CreateValuationRequestDto dto);
    Task<ValuationRequestDto> UpdateStatusAsync(int id, UpdateStatusDto dto);
}
