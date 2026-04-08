using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.Core.Entities;

namespace RealEstate.DAL.Configurations;

public sealed class MetroTranslationConfiguration : IEntityTypeConfiguration<MetroTranslation>
{
    public void Configure(EntityTypeBuilder<MetroTranslation> builder)
    {
        builder.Property(x => x.LanguageCode).HasMaxLength(5).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();

        builder.HasOne(x => x.MetroStation)
            .WithMany(x => x.Translations)
            .HasForeignKey(x => x.MetroStationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.MetroStationId, x.LanguageCode }).IsUnique();
    }
}
