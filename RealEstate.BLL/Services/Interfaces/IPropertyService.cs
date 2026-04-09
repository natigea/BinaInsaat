using RealEstate.BLL.DTOs.Property;

namespace RealEstate.BLL.Services.Interfaces;

public interface IPropertyService
{
    Task<IReadOnlyCollection<PropertyDto>> GetAllAsync(PropertyFilterDto filter, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto?> GetByIdAsync(int id, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto> CreateAsync(PropertyCreateDto dto, CancellationToken cancellationToken = default);
    Task<PropertyDto> UpdateAsync(int id, PropertyCreateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<PropertyDto> CreateForUserAsync(PropertyCreateDto dto, int ownerUserId, CancellationToken cancellationToken = default);
    Task<PropertyDto> UpdateForUserAsync(int id, PropertyCreateDto dto, int actorUserId, bool isAdmin, CancellationToken cancellationToken = default);
    Task DeleteForUserAsync(int id, int actorUserId, bool isAdmin, CancellationToken cancellationToken = default);
}
