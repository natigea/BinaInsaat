namespace RealEstate.Core.Entities;

public sealed class PropertyTranslation : BaseEntity
{
    public int PropertyId { get; set; }
    public string LanguageCode { get; set; } = "en";
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Property Property { get; set; } = null!;
}
