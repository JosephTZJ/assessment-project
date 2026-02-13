namespace PropertyValuation.Application.DTOs;

public class ValuationRequestDto
{
    public int Id { get; set; }
    public string PropertyAddress { get; set; } = string.Empty;
    public int PropertyTypeId { get; set; }
    public string PropertyTypeName { get; set; } = string.Empty;
    public decimal RequestedValue { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public string? Remarks { get; set; }
}
