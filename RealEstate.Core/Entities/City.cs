namespace RealEstate.Core.Entities;

public sealed class City : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<District> Districts { get; set; } = new List<District>();
    public ICollection<MetroStation> MetroStations { get; set; } = new List<MetroStation>();
    public ICollection<CityTranslation> Translations { get; set; } = new List<CityTranslation>();
}
