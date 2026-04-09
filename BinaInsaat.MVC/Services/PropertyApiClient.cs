using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using BinaInsaat.MVC.Models.Api.Properties;
using BinaInsaat.MVC.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace BinaInsaat.MVC.Services;

public sealed class PropertyApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor) : IPropertyApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<ApiResult<IReadOnlyCollection<PropertyApiDto>>> GetAllAsync(PropertyFilterApiDto filter, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, $"api/properties{BuildQueryString(filter)}");
        var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<IReadOnlyCollection<PropertyApiDto>>.Fail(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        var items = await response.Content.ReadFromJsonAsync<List<PropertyApiDto>>(JsonOptions, cancellationToken) ?? [];
        return ApiResult<IReadOnlyCollection<PropertyApiDto>>.Ok(items);
    }

    public async Task<ApiResult<PropertyApiDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, $"api/properties/{id}");
        var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<PropertyApiDto>.Fail(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        var item = await response.Content.ReadFromJsonAsync<PropertyApiDto>(JsonOptions, cancellationToken);
        if (item is null)
        {
            return ApiResult<PropertyApiDto>.Fail("Объявление не найдено.", 404);
        }

        return ApiResult<PropertyApiDto>.Ok(item);
    }

    public async Task<ApiResult<PropertyApiDto>> CreateAsync(PropertyCreateApiDto dto, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Post, "api/properties", dto);
        var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<PropertyApiDto>.Fail(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        var created = await response.Content.ReadFromJsonAsync<PropertyApiDto>(JsonOptions, cancellationToken);
        return created is null
            ? ApiResult<PropertyApiDto>.Fail("Некорректный ответ API при создании объявления.", 500)
            : ApiResult<PropertyApiDto>.Ok(created, (int)response.StatusCode);
    }

    public async Task<ApiResult<PropertyApiDto>> UpdateAsync(int id, PropertyCreateApiDto dto, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Put, $"api/properties/{id}", dto);
        var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<PropertyApiDto>.Fail(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        var updated = await response.Content.ReadFromJsonAsync<PropertyApiDto>(JsonOptions, cancellationToken);
        return updated is null
            ? ApiResult<PropertyApiDto>.Fail("Некорректный ответ API при обновлении объявления.", 500)
            : ApiResult<PropertyApiDto>.Ok(updated);
    }

    public async Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Delete, $"api/properties/{id}");
        var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<bool>.Fail(await ReadErrorAsync(response, cancellationToken), (int)response.StatusCode);
        }

        return ApiResult<bool>.Ok(true, (int)response.StatusCode);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string uri, object? payload = null)
    {
        var request = new HttpRequestMessage(method, uri);

        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        request.Headers.AcceptLanguage.ParseAdd(culture is "en" or "az" or "ru" ? culture : "en");

        var token = httpContextAccessor.HttpContext?.User.FindFirstValue("access_token");
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        if (payload is not null)
        {
            request.Content = JsonContent.Create(payload, options: JsonOptions);
        }

        return request;
    }

    private static string BuildQueryString(PropertyFilterApiDto filter)
    {
        var query = new List<string>();

        void Add(string key, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                query.Add($"{key}={Uri.EscapeDataString(value)}");
            }
        }

        Add("SearchTerm", filter.SearchTerm);
        Add("PriceMin", filter.PriceMin?.ToString(CultureInfo.InvariantCulture));
        Add("PriceMax", filter.PriceMax?.ToString(CultureInfo.InvariantCulture));
        Add("RoomsCount", filter.RoomsCount?.ToString(CultureInfo.InvariantCulture));
        Add("CityId", filter.CityId?.ToString(CultureInfo.InvariantCulture));
        Add("DistrictId", filter.DistrictId?.ToString(CultureInfo.InvariantCulture));
        Add("MetroStationId", filter.MetroStationId?.ToString(CultureInfo.InvariantCulture));
        Add("AreaMin", filter.AreaMin?.ToString(CultureInfo.InvariantCulture));
        Add("AreaMax", filter.AreaMax?.ToString(CultureInfo.InvariantCulture));
        Add("Floor", filter.Floor?.ToString(CultureInfo.InvariantCulture));
        Add("HasRepair", filter.HasRepair?.ToString());
        Add("HasFurniture", filter.HasFurniture?.ToString());
        Add("PropertyType", filter.PropertyType?.ToString());
        Add("ListingType", filter.ListingType?.ToString());
        Add("Page", filter.Page.ToString(CultureInfo.InvariantCulture));
        Add("PageSize", filter.PageSize.ToString(CultureInfo.InvariantCulture));
        Add("SortBy", filter.SortBy);

        return query.Count == 0 ? string.Empty : $"?{string.Join("&", query)}";
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized || response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            return "API вернуло отказ в доступе. Выполните вход и повторите действие.";
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            return $"API error: {(int)response.StatusCode} {response.ReasonPhrase}";
        }

        return body.Length > 350 ? body[..350] : body;
    }
}
