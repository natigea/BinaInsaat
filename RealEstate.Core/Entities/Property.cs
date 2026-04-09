using RealEstate.Core.Enums;

namespace RealEstate.Core.Entities;

public sealed class Property : BaseEntity
{
    public int? OwnerUserId { get; set; }

    public decimal Price { get; set; }
    public int RoomsCount { get; set; }
    public decimal Area { get; set; }
    public int Floor { get; set; }
    public bool HasRepair { get; set; }
    public bool HasFurniture { get; set; }

    public PropertyType PropertyType { get; set; }
    public ListingType ListingType { get; set; }

    public int CityId { get; set; }
    public int? DistrictId { get; set; }
    public int? SettlementId { get; set; }

    public City City { get; set; } = null!;
    public District? District { get; set; }
    public Settlement? Settlement { get; set; }
    public User? OwnerUser { get; set; }

    public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
    public ICollection<PropertyTranslation> Translations { get; set; } = new List<PropertyTranslation>();
    public ICollection<PropertyMetroStation> PropertyMetroStations { get; set; } = new List<PropertyMetroStation>();
}
