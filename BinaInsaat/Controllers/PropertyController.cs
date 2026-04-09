using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate.BLL.DTOs.Property;
using RealEstate.BLL.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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
    [Authorize]
    public async Task<IActionResult> Create([FromBody] PropertyCreateDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var created = await propertyService.CreateForUserAsync(dto, userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] PropertyCreateDto dto, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");
        var updated = await propertyService.UpdateForUserAsync(id, dto, userId, isAdmin, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");
        await propertyService.DeleteForUserAsync(id, userId, isAdmin, cancellationToken);
        return NoContent();
    }

    private int GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(value, out var userId) || userId <= 0)
        {
            throw new UnauthorizedAccessException("Invalid user identity.");
        }

        return userId;
    }
}
