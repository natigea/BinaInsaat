namespace RealEstate.Core.Entities;

public sealed class Property : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int RoomsCount { get; set; }
    public decimal Area { get; set; }
    public int Floor { get; set; }
    public bool HasRepair { get; set; }
    public bool HasFurniture { get; set; }
    public string? District { get; set; }

    public int PropertyTypeId { get; set; }
    public int ListingTypeId { get; set; }
    public int CityId { get; set; }
    public int? MetroStationId { get; set; }

    public PropertyType PropertyType { get; set; } = null!;
    public ListingType ListingType { get; set; } = null!;
    public City City { get; set; } = null!;
    public MetroStation? MetroStation { get; set; }
    public ICollection<Image> Images { get; set; } = new List<Image>();
    public ICollection<PropertyTranslation> Translations { get; set; } = new List<PropertyTranslation>();
}
