using BinaInsaat.MVC.Models.Api.Properties;

namespace BinaInsaat.MVC.Services.Interfaces;

public interface IPropertyApiClient
{
    Task<ApiResult<IReadOnlyCollection<PropertyApiDto>>> GetAllAsync(PropertyFilterApiDto filter, CancellationToken cancellationToken = default);
    Task<ApiResult<PropertyApiDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<PropertyApiDto>> CreateAsync(PropertyCreateApiDto dto, CancellationToken cancellationToken = default);
    Task<ApiResult<PropertyApiDto>> UpdateAsync(int id, PropertyCreateApiDto dto, CancellationToken cancellationToken = default);
    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
