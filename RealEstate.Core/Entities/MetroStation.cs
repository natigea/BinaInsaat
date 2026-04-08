namespace RealEstate.Core.Entities;

public sealed class MetroStation : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }

    public City City { get; set; } = null!;
    public ICollection<PropertyMetroStation> PropertyMetroStations { get; set; } = new List<PropertyMetroStation>();
    public ICollection<MetroTranslation> Translations { get; set; } = new List<MetroTranslation>();
}
