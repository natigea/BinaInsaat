namespace RealEstate.Core.Entities;

public sealed class PropertyImage : BaseEntity
{
    public int PropertyId { get; set; }
    public string Url { get; set; } = string.Empty;

    public Property Property { get; set; } = null!;
}
