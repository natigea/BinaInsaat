namespace BinaInsaat.Models.Properties;

public sealed class PropertyCardViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Address { get; init; } = string.Empty;
    public decimal Area { get; init; }
    public int RoomsCount { get; init; }
    public string PropertyType { get; init; } = string.Empty;
    public string ListingType { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
}
