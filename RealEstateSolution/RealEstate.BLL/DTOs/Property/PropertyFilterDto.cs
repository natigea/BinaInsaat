namespace RealEstate.BLL.DTOs.Property;

public sealed class PropertyFilterDto
{
    public decimal? PriceMin { get; init; }
    public decimal? PriceMax { get; init; }
    public int? RoomsCount { get; init; }
    public int? CityId { get; init; }
    public string? District { get; init; }
    public int? MetroStationId { get; init; }
    public decimal? AreaMin { get; init; }
    public decimal? AreaMax { get; init; }
    public int? Floor { get; init; }
    public bool? HasRepair { get; init; }
    public bool? HasFurniture { get; init; }
    public int? PropertyTypeId { get; init; }
    public int? ListingTypeId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string Sort { get; init; } = "createdAt_desc";
}
