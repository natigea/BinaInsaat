namespace RealEstate.Core.Entities;

public sealed class MetroTranslation : BaseEntity
{
    public int MetroStationId { get; set; }
    public string LanguageCode { get; set; } = "en";
    public string Name { get; set; } = string.Empty;

    public MetroStation MetroStation { get; set; } = null!;
}
