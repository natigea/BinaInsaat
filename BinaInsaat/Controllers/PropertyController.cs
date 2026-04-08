using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.BLL.DTOs.Property;
using RealEstate.BLL.Services.Interfaces;

namespace BinaInsaat.Controllers;

[ApiController]
[Route("api/properties")]
public sealed class PropertyController(IPropertyService propertyService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get([FromQuery] PropertyFilterDto filter, CancellationToken cancellationToken)
    {
        var language = Request.Headers.AcceptLanguage.ToString();
        var data = await propertyService.GetAllAsync(filter, language, cancellationToken);
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var language = Request.Headers.AcceptLanguage.ToString();
        var property = await propertyService.GetByIdAsync(id, language, cancellationToken);
        return property is null ? NotFound() : Ok(property);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] PropertyCreateDto dto, CancellationToken cancellationToken)
    {
        var created = await propertyService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] PropertyCreateDto dto, CancellationToken cancellationToken)
    {
        var updated = await propertyService.UpdateAsync(id, dto, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await propertyService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
