using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate.Core.Enums;

namespace BinaInsaat.MVC.Models.Properties;

public sealed class PropertyIndexViewModel
{
    public string? SearchTerm { get; init; }
    public int? CityId { get; init; }
    public int? MetroStationId { get; init; }
    public int? RoomsCount { get; init; }
    public decimal? PriceMin { get; init; }
    public decimal? PriceMax { get; init; }
    public PropertyType? PropertyType { get; init; }
    public ListingType? ListingType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 9;
    public string SortBy { get; init; } = "created_desc";
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage { get; init; }
    public IReadOnlyCollection<PropertyListItemViewModel> Items { get; init; } = Array.Empty<PropertyListItemViewModel>();
    public IEnumerable<SelectListItem> CityOptions { get; init; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> MetroOptions { get; init; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> PropertyTypeOptions { get; init; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> ListingTypeOptions { get; init; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> SortOptions { get; init; } = Array.Empty<SelectListItem>();
}
