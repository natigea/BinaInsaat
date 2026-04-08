using Microsoft.EntityFrameworkCore;
using RealEstate.Core.Entities;
using RealEstate.Core.Enums;

namespace RealEstate.DAL.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<PropertyType> PropertyTypes => Set<PropertyType>();
    public DbSet<ListingType> ListingTypes => Set<ListingType>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<MetroStation> MetroStations => Set<MetroStation>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<PropertyTranslation> PropertyTranslations => Set<PropertyTranslation>();
    public DbSet<CityTranslation> CityTranslations => Set<CityTranslation>();
    public DbSet<MetroTranslation> MetroTranslations => Set<MetroTranslation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<PropertyType>().HasData(
            new PropertyType { Id = (int)PropertyTypeEnum.Apartment, Name = nameof(PropertyTypeEnum.Apartment), CreatedAt = DateTime.UtcNow },
            new PropertyType { Id = (int)PropertyTypeEnum.Land, Name = nameof(PropertyTypeEnum.Land), CreatedAt = DateTime.UtcNow },
            new PropertyType { Id = (int)PropertyTypeEnum.Garage, Name = nameof(PropertyTypeEnum.Garage), CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<ListingType>().HasData(
            new ListingType { Id = (int)ListingTypeEnum.Sale, Name = nameof(ListingTypeEnum.Sale), CreatedAt = DateTime.UtcNow },
            new ListingType { Id = (int)ListingTypeEnum.Rent, Name = nameof(ListingTypeEnum.Rent), CreatedAt = DateTime.UtcNow },
            new ListingType { Id = (int)ListingTypeEnum.Purchase, Name = nameof(ListingTypeEnum.Purchase), CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<City>().HasData(
            new City { Id = 1, Name = "Baku", CreatedAt = DateTime.UtcNow },
            new City { Id = 2, Name = "Sumqayit", CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<MetroStation>().HasData(
            new MetroStation { Id = 1, Name = "Nizami", CityId = 1, CreatedAt = DateTime.UtcNow },
            new MetroStation { Id = 2, Name = "28 May", CityId = 1, CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<Property>().HasData(
            new Property
            {
                Id = 1,
                Title = "Modern apartment in city center",
                Description = "Spacious and bright apartment near metro station.",
                Price = 220000,
                RoomsCount = 3,
                Area = 118,
                Floor = 9,
                HasRepair = true,
                HasFurniture = true,
                PropertyTypeId = (int)PropertyTypeEnum.Apartment,
                ListingTypeId = (int)ListingTypeEnum.Sale,
                CityId = 1,
                MetroStationId = 2,
                District = "Nasimi",
                CreatedAt = DateTime.UtcNow
            });

        modelBuilder.Entity<CityTranslation>().HasData(
            new CityTranslation { Id = 1, CityId = 1, LanguageCode = "en", Name = "Baku", CreatedAt = DateTime.UtcNow },
            new CityTranslation { Id = 2, CityId = 1, LanguageCode = "ru", Name = "Баку", CreatedAt = DateTime.UtcNow },
            new CityTranslation { Id = 3, CityId = 1, LanguageCode = "az", Name = "Bakı", CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<MetroTranslation>().HasData(
            new MetroTranslation { Id = 1, MetroStationId = 1, LanguageCode = "en", Name = "Nizami", CreatedAt = DateTime.UtcNow },
            new MetroTranslation { Id = 2, MetroStationId = 1, LanguageCode = "ru", Name = "Низами", CreatedAt = DateTime.UtcNow },
            new MetroTranslation { Id = 3, MetroStationId = 1, LanguageCode = "az", Name = "Nizami", CreatedAt = DateTime.UtcNow });

        modelBuilder.Entity<PropertyTranslation>().HasData(
            new PropertyTranslation
            {
                Id = 1,
                PropertyId = 1,
                LanguageCode = "en",
                Title = "Modern apartment in city center",
                Description = "Spacious and bright apartment near metro station.",
                CreatedAt = DateTime.UtcNow
            },
            new PropertyTranslation
            {
                Id = 2,
                PropertyId = 1,
                LanguageCode = "ru",
                Title = "Современная квартира в центре города",
                Description = "Просторная и светлая квартира рядом с метро.",
                CreatedAt = DateTime.UtcNow
            },
            new PropertyTranslation
            {
                Id = 3,
                PropertyId = 1,
                LanguageCode = "az",
                Title = "Şəhər mərkəzində müasir mənzil",
                Description = "Metronun yaxınlığında geniş və işıqlı mənzil.",
                CreatedAt = DateTime.UtcNow
            });

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
