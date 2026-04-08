namespace RealEstate.Core.Entities;

public sealed class ListingType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<Property> Properties { get; set; } = new List<Property>();
}
