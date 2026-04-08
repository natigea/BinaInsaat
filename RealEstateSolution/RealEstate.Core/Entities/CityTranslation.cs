namespace RealEstate.Core.Entities;

public sealed class CityTranslation : BaseEntity
{
    public int CityId { get; set; }
    public string LanguageCode { get; set; } = "en";
    public string Name { get; set; } = string.Empty;

    public City City { get; set; } = null!;
}
