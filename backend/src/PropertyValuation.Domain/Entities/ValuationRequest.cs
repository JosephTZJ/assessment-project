using PropertyValuation.Domain.Enums;

namespace PropertyValuation.Domain.Entities;

public class ValuationRequest
{
    public int Id { get; set; }
    public string PropertyAddress { get; set; } = string.Empty;
    public int PropertyTypeId { get; set; }
    public decimal RequestedValue { get; set; }
    public ValuationStatus Status { get; set; }
    public DateTime RequestDate { get; set; }
    public string? Remarks { get; set; }

    // Navigation property
    public PropertyType PropertyType { get; set; } = null!;
}
