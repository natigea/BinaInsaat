namespace RealEstate.BLL.DTOs.Property;

public sealed class PropertyDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int RoomsCount { get; init; }
    public decimal Area { get; init; }
    public int Floor { get; init; }
    public bool HasRepair { get; init; }
    public bool HasFurniture { get; init; }
    public string? District { get; init; }
    public int PropertyTypeId { get; init; }
    public string PropertyTypeName { get; init; } = string.Empty;
    public int ListingTypeId { get; init; }
    public string ListingTypeName { get; init; } = string.Empty;
    public int CityId { get; init; }
    public string CityName { get; init; } = string.Empty;
    public int? MetroStationId { get; init; }
    public string? MetroStationName { get; init; }
    public IReadOnlyCollection<string> ImageUrls { get; init; } = Array.Empty<string>();
    public DateTime CreatedAt { get; init; }
}
