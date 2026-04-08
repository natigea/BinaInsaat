using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Core.Entities;

namespace RealEstate.DAL.Configurations;

public sealed class ListingTypeConfiguration : IEntityTypeConfiguration<ListingType>
{
    public void Configure(EntityTypeBuilder<ListingType> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
    }
}
