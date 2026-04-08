namespace RealEstate.BLL.DTOs.Property;

public class CreatePropertyDto
{
    public decimal Price { get; init; }
    public int RoomsCount { get; init; }
    public decimal Area { get; init; }
    public int Floor { get; init; }
    public bool HasRepair { get; init; }
    public bool HasFurniture { get; init; }
    public string? District { get; init; }
    public int PropertyTypeId { get; init; }
    public int ListingTypeId { get; init; }
    public int CityId { get; init; }
    public int? MetroStationId { get; init; }
    public List<string> ImageUrls { get; init; } = [];
    public List<PropertyTranslationDto> Translations { get; init; } = [];
}
