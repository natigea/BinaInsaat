using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Core.Entities;

namespace RealEstate.DAL.Configurations;

public sealed class MetroStationConfiguration : IEntityTypeConfiguration<MetroStation>
{
    public void Configure(EntityTypeBuilder<MetroStation> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();

        builder.HasOne(x => x.City)
            .WithMany(x => x.MetroStations)
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
