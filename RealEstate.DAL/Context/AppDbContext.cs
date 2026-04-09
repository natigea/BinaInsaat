using Microsoft.EntityFrameworkCore;
using RealEstate.Core.Entities;

namespace RealEstate.DAL.Context;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Settlement> Settlements => Set<Settlement>();
    public DbSet<MetroStation> MetroStations => Set<MetroStation>();
    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();
    public DbSet<PropertyTranslation> PropertyTranslations => Set<PropertyTranslation>();
    public DbSet<CityTranslation> CityTranslations => Set<CityTranslation>();
    public DbSet<MetroTranslation> MetroTranslations => Set<MetroTranslation>();
    public DbSet<PropertyMetroStation> PropertyMetroStations => Set<PropertyMetroStation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Email).HasMaxLength(150).IsRequired();
            builder.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            builder.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<City>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();

            builder.HasData(
                new City { Id = 1, Name = "Баку", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 2, Name = "Гянджа", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 3, Name = "Сумгаит", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 4, Name = "Ленкорань", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 5, Name = "Шеки", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 6, Name = "Габала", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new City { Id = 7, Name = "Нахчыван", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<District>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.HasOne(x => x.City).WithMany(x => x.Districts).HasForeignKey(x => x.CityId);

            builder.HasData(
                new District { Id = 101, Name = "Насиминский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 102, Name = "Наримановский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 103, Name = "Ясамальский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 104, Name = "Сабаильский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 105, Name = "Хатаинский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 106, Name = "Бинагадинский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new District { Id = 107, Name = "Низаминский", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<Settlement>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.HasOne(x => x.District).WithMany(x => x.Settlements).HasForeignKey(x => x.DistrictId);

            builder.HasData(
                new Settlement { Id = 201, Name = "Бадамдар", DistrictId = 104, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Settlement { Id = 202, Name = "Ахмедлы", DistrictId = 105, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Settlement { Id = 203, Name = "8-й километр", DistrictId = 107, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<MetroStation>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.HasOne(x => x.City).WithMany(x => x.MetroStations).HasForeignKey(x => x.CityId);

            builder.HasData(
                new MetroStation { Id = 301, Name = "28 May", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MetroStation { Id = 302, Name = "Sahil", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MetroStation { Id = 303, Name = "Icherisheher", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MetroStation { Id = 304, Name = "Nariman Narimanov", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MetroStation { Id = 305, Name = "Elmler Akademiyasi", CityId = 1, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        });

        modelBuilder.Entity<Property>(builder =>
        {
            builder.Property(x => x.Price).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Area).HasColumnType("decimal(10,2)");

            builder.HasOne(x => x.OwnerUser)
                .WithMany()
                .HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Исправленные связи для устранения циклов (Multiple Cascade Paths)
            builder.HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.District)
                .WithMany(x => x.Properties)
                .HasForeignKey(x => x.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Settlement)
                .WithMany(x => x.Properties)
                .HasForeignKey(x => x.SettlementId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PropertyImage>(builder =>
        {
            builder.Property(x => x.Url).HasMaxLength(500).IsRequired();
            builder.HasOne(x => x.Property).WithMany(x => x.Images).HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PropertyTranslation>(builder =>
        {
            builder.Property(x => x.LanguageCode).HasMaxLength(5).IsRequired();
            builder.Property(x => x.Title).HasMaxLength(250).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            builder.HasOne(x => x.Property).WithMany(x => x.Translations).HasForeignKey(x => x.PropertyId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.PropertyId, x.LanguageCode }).IsUnique();
        });

        modelBuilder.Entity<CityTranslation>(builder =>
        {
            builder.Property(x => x.LanguageCode).HasMaxLength(5).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.HasOne(x => x.City).WithMany(x => x.Translations).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.CityId, x.LanguageCode }).IsUnique();
        });

        modelBuilder.Entity<MetroTranslation>(builder =>
        {
            builder.Property(x => x.LanguageCode).HasMaxLength(5).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.HasOne(x => x.MetroStation).WithMany(x => x.Translations).HasForeignKey(x => x.MetroStationId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => new { x.MetroStationId, x.LanguageCode }).IsUnique();
        });

        modelBuilder.Entity<PropertyMetroStation>(builder =>
        {
            builder.HasKey(x => new { x.PropertyId, x.MetroStationId });
            builder.HasOne(x => x.Property).WithMany(x => x.PropertyMetroStations).HasForeignKey(x => x.PropertyId);
            builder.HasOne(x => x.MetroStation).WithMany(x => x.PropertyMetroStations).HasForeignKey(x => x.MetroStationId);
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