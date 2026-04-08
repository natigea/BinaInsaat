namespace RealEstate.Core.Entities;

public sealed class MetroStation : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }

    public City City { get; set; } = null!;
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<MetroTranslation> Translations { get; set; } = new List<MetroTranslation>();
}
