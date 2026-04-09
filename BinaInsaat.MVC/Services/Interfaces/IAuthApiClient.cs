using BinaInsaat.MVC.Models.Api.Auth;

namespace BinaInsaat.MVC.Services.Interfaces;

public interface IAuthApiClient
{
    Task<ApiResult<AuthResponseApiDto>> LoginAsync(LoginApiDto dto, CancellationToken cancellationToken = default);
    Task<ApiResult<AuthResponseApiDto>> RegisterAsync(RegisterApiDto dto, CancellationToken cancellationToken = default);
}
