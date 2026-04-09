using System.Net.Http.Json;
using System.Text.Json;
using BinaInsaat.MVC.Models.Api.Auth;
using BinaInsaat.MVC.Services.Interfaces;

namespace BinaInsaat.MVC.Services;

public sealed class AuthApiClient(HttpClient httpClient) : IAuthApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ApiResult<AuthResponseApiDto>> LoginAsync(LoginApiDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/login", dto, JsonOptions, cancellationToken);
        return await ReadAuthResponseAsync(response, cancellationToken);
    }

    public async Task<ApiResult<AuthResponseApiDto>> RegisterAsync(RegisterApiDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/register", dto, JsonOptions, cancellationToken);
        return await ReadAuthResponseAsync(response, cancellationToken);
    }

    private static async Task<ApiResult<AuthResponseApiDto>> ReadAuthResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(error))
            {
                error = $"API error: {(int)response.StatusCode} {response.ReasonPhrase}";
            }

            return ApiResult<AuthResponseApiDto>.Fail(error, (int)response.StatusCode);
        }

        var payload = await response.Content.ReadFromJsonAsync<AuthResponseApiDto>(JsonOptions, cancellationToken);
        return payload is null
            ? ApiResult<AuthResponseApiDto>.Fail("Не удалось прочитать ответ авторизации.", 500)
            : ApiResult<AuthResponseApiDto>.Ok(payload, (int)response.StatusCode);
    }
}
