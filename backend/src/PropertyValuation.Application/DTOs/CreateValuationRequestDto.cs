namespace PropertyValuation.Application.DTOs;

public class CreateValuationRequestDto
{
    public string PropertyAddress { get; set; } = string.Empty;
    public int PropertyTypeId { get; set; }
    public decimal RequestedValue { get; set; }
    public string? Remarks { get; set; }
}
