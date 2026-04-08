namespace BinaInsaat.Models.Properties;

public sealed class PropertyDetailsViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public decimal Area { get; init; }
    public int RoomsCount { get; init; }
    public int Floor { get; init; }
    public bool HasRepair { get; init; }
    public bool HasFurniture { get; init; }
    public string City { get; init; } = string.Empty;
    public string District { get; init; } = string.Empty;
    public IReadOnlyCollection<string> MetroStations { get; init; } = Array.Empty<string>();
    public string PropertyType { get; init; } = string.Empty;
    public string ListingType { get; init; } = string.Empty;
    public IReadOnlyCollection<string> Images { get; init; } = Array.Empty<string>();
}
