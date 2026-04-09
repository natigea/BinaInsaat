namespace RealEstate.BLL.DTOs.Property;

using RealEstate.Core.Enums;

public sealed class PropertyFilterDto
{
    public string? SearchTerm { get; init; }
    public decimal? PriceMin { get; init; }
    public decimal? PriceMax { get; init; }
    public int? RoomsCount { get; init; }
    public int? CityId { get; init; }
    public int? DistrictId { get; init; }
    public int? MetroStationId { get; init; }
    public decimal? AreaMin { get; init; }
    public decimal? AreaMax { get; init; }
    public int? Floor { get; init; }
    public bool? HasRepair { get; init; }
    public bool? HasFurniture { get; init; }
    public PropertyType? PropertyType { get; init; }
    public ListingType? ListingType { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string SortBy { get; init; } = "created_desc";
}
