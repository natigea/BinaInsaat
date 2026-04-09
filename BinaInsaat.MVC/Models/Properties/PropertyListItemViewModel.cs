namespace BinaInsaat.MVC.Models.Properties;

public sealed class PropertyListItemViewModel
{
    public int Id { get; init; }
    public bool CanManage { get; init; }
    public string Title { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int RoomsCount { get; init; }
    public decimal Area { get; init; }
    public string PropertyType { get; init; } = string.Empty;
    public string ListingType { get; init; } = string.Empty;
    public string Location { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
}
