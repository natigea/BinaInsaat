namespace RealEstate.BLL.DTOs.Property;

public sealed class PropertyTranslationDto
{
    public string LanguageCode { get; init; } = "en";
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
