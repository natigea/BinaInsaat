using RealEstate.BLL.DTOs.Common;
using RealEstate.BLL.DTOs.Property;

namespace RealEstate.BLL.Interfaces;

public interface IPropertyService
{
    Task<PagedResultDto<PropertyDto>> GetAllAsync(PropertyFilterDto filter, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto?> GetByIdAsync(int id, string languageCode, CancellationToken cancellationToken = default);
    Task<PropertyDto> CreateAsync(CreatePropertyDto dto, CancellationToken cancellationToken = default);
    Task<PropertyDto> UpdateAsync(int id, UpdatePropertyDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
