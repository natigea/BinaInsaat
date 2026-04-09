using RealEstate.Core.Enums;

namespace BinaInsaat.MVC.Models.Api.Properties;

public sealed class PropertyApiDto
{
    public int Id { get; init; }
    public int? OwnerUserId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int RoomsCount { get; init; }
    public decimal Area { get; init; }
    public int Floor { get; init; }
    public bool HasRepair { get; init; }
    public bool HasFurniture { get; init; }
    public PropertyType PropertyType { get; init; }
    public ListingType ListingType { get; init; }
    public int CityId { get; init; }
    public int? DistrictId { get; init; }
    public int? SettlementId { get; init; }
    public IReadOnlyCollection<int> MetroStationIds { get; init; } = Array.Empty<int>();
    public IReadOnlyCollection<string> ImageUrls { get; init; } = Array.Empty<string>();
}
