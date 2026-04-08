using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Core.Entities;

namespace RealEstate.DAL.Configurations;

public sealed class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(3000).IsRequired();
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Area).HasColumnType("decimal(10,2)");
        builder.Property(x => x.District).HasMaxLength(150);

        builder.HasOne(x => x.PropertyType)
            .WithMany(x => x.Properties)
            .HasForeignKey(x => x.PropertyTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ListingType)
            .WithMany(x => x.Properties)
            .HasForeignKey(x => x.ListingTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany(x => x.Properties)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MetroStation)
            .WithMany(x => x.Properties)
            .HasForeignKey(x => x.MetroStationId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
