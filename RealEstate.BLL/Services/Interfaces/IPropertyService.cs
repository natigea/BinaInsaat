using RealEstate.BLL.DTOs.Property;

namespace RealEstate.BLL.Services.Interfaces;

public interface IPropertyService
{
    Task<IReadOnlyCollection<PropertyDto>> GetAllAsync(PropertyFilterDto filter, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto?> GetByIdAsync(int id, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto> CreateAsync(PropertyCreateDto dto, CancellationToken cancellationToken = default);
    Task<PropertyDto> UpdateAsync(int id, PropertyCreateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
