using Microsoft.AspNetCore.Mvc;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Services;

namespace PropertyValuation.API.Controllers;

[ApiController]
[Route("api/property-types")]
public class PropertyTypesController : ControllerBase
{
    private readonly IPropertyTypeService _service;

    public PropertyTypesController(IPropertyTypeService service)
    {
        _service = service;
    }

    /// <summary>
    /// Get all active property types.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PropertyTypeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllActiveAsync();
        return Ok(result);
    }
}
