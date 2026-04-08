namespace RealEstate.Core.Entities;

public sealed class District : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }

    public City City { get; set; } = null!;
    public ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();
    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
