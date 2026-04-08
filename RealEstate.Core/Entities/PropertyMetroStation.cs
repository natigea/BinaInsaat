namespace RealEstate.Core.Entities;

public sealed class PropertyMetroStation
{
    public int PropertyId { get; set; }
    public int MetroStationId { get; set; }

    public Property Property { get; set; } = null!;
    public MetroStation MetroStation { get; set; } = null!;
}
