namespace RealEstate.Core.Entities;

public sealed class Settlement : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int DistrictId { get; set; }

    public District District { get; set; } = null!;
    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
