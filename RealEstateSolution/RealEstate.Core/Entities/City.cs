namespace RealEstate.Core.Entities;

public sealed class City : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<MetroStation> MetroStations { get; set; } = new List<MetroStation>();
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<CityTranslation> Translations { get; set; } = new List<CityTranslation>();
}
