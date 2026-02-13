using Microsoft.AspNetCore.Mvc;
using PropertyValuation.Application.DTOs;
using PropertyValuation.Application.Services;

namespace PropertyValuation.API.Controllers;

[ApiController]
[Route("api/valuation-requests")]
public class ValuationRequestsController : ControllerBase
{
    private readonly IValuationRequestService _service;

    public ValuationRequestsController(IValuationRequestService service)
    {
        _service = service;
    }

    /// <summary>
    /// Get all valuation requests with property type details.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ValuationRequestDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    /// <summary>
    /// Get a single valuation request by id.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ValuationRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Create a new valuation request. Status defaults to Draft, RequestDate is set server-side.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ValuationRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateValuationRequestDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update the status of a valuation request. Valid transitions: Draft → Submitted → InProgress.
    /// </summary>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(ValuationRequestDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var result = await _service.UpdateStatusAsync(id, dto);
        return Ok(result);
    }
}
