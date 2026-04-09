using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RealEstate.BLL.DTOs.Property;
using RealEstate.BLL.Services.Interfaces;
using RealEstate.Core.Entities;
using RealEstate.DAL.Repositories.Interfaces;

namespace RealEstate.BLL.Services.Implementations;

public sealed class PropertyService(IUnitOfWork unitOfWork, IMapper mapper) : IPropertyService
{
    public async Task<IReadOnlyCollection<PropertyDto>> GetAllAsync(PropertyFilterDto filter, string languageCode, CancellationToken cancellationToken = default)
    {
        IQueryable<Property> query = unitOfWork.Repository<Property>()
            .Query()
            .AsNoTracking()
            .AsSplitQuery() // important
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .Include(x => x.PropertyMetroStations);

        if (filter.PriceMin.HasValue) query = query.Where(x => x.Price >= filter.PriceMin.Value);
        if (filter.PriceMax.HasValue) query = query.Where(x => x.Price <= filter.PriceMax.Value);
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var search = filter.SearchTerm.Trim().ToLower();
            query = query.Where(x => x.Translations.Any(t =>
                t.Title.ToLower().Contains(search) ||
                t.Description.ToLower().Contains(search)));
        }
        if (filter.RoomsCount.HasValue) query = query.Where(x => x.RoomsCount == filter.RoomsCount.Value);
        if (filter.CityId.HasValue) query = query.Where(x => x.CityId == filter.CityId.Value);
        if (filter.DistrictId.HasValue) query = query.Where(x => x.DistrictId == filter.DistrictId.Value);
        if (filter.MetroStationId.HasValue) query = query.Where(x => x.PropertyMetroStations.Any(m => m.MetroStationId == filter.MetroStationId.Value));
        if (filter.AreaMin.HasValue) query = query.Where(x => x.Area >= filter.AreaMin.Value);
        if (filter.AreaMax.HasValue) query = query.Where(x => x.Area <= filter.AreaMax.Value);
        if (filter.Floor.HasValue) query = query.Where(x => x.Floor == filter.Floor.Value);
        if (filter.HasRepair.HasValue) query = query.Where(x => x.HasRepair == filter.HasRepair.Value);
        if (filter.HasFurniture.HasValue) query = query.Where(x => x.HasFurniture == filter.HasFurniture.Value);
        if (filter.PropertyType.HasValue) query = query.Where(x => x.PropertyType == filter.PropertyType.Value);
        if (filter.ListingType.HasValue) query = query.Where(x => x.ListingType == filter.ListingType.Value);

        query = (filter.SortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(x => x.Price),
            "price_desc" => query.OrderByDescending(x => x.Price),
            "area_asc" => query.OrderBy(x => x.Area),
            "area_desc" => query.OrderByDescending(x => x.Area),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var items = await query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize).ToListAsync(cancellationToken);
        var lang = NormalizeLanguage(languageCode);

        return items.Select(x => MapWithTranslation(x, lang)).ToArray();
    }

    public async Task<PropertyDto?> GetByIdAsync(int id, string languageCode, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.Repository<Property>()
            .Query()
            .AsNoTracking()
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .Include(x => x.PropertyMetroStations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null ? null : MapWithTranslation(entity, NormalizeLanguage(languageCode));
    }

    public async Task<PropertyDto> CreateAsync(PropertyCreateDto dto, CancellationToken cancellationToken = default)
    {
        return await CreateForUserAsync(dto, 0, cancellationToken);
    }

    public async Task<PropertyDto> CreateForUserAsync(PropertyCreateDto dto, int ownerUserId, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var property = new Property
        {
            OwnerUserId = ownerUserId > 0 ? ownerUserId : null,
            Price = dto.Price,
            RoomsCount = dto.RoomsCount,
            Area = dto.Area,
            Floor = dto.Floor,
            HasRepair = dto.HasRepair,
            HasFurniture = dto.HasFurniture,
            PropertyType = dto.PropertyType,
            ListingType = dto.ListingType,
            CityId = dto.CityId,
            DistrictId = dto.DistrictId,
            SettlementId = dto.SettlementId,
            Images = dto.ImageUrls.Select(x => new PropertyImage { Url = x }).ToList(),
            Translations = dto.Translations.Select(x => new PropertyTranslation
            {
                LanguageCode = x.Key,
                Title = x.Value.Title,
                Description = x.Value.Description
            }).ToList(),
            PropertyMetroStations = dto.MetroStationIds.Distinct().Select(id => new PropertyMetroStation { MetroStationId = id }).ToList()
        };

        await unitOfWork.Repository<Property>().AddAsync(property, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(property.Id, "en", cancellationToken))!;
    }

    public async Task<PropertyDto> UpdateAsync(int id, PropertyCreateDto dto, CancellationToken cancellationToken = default)
    {
        return await UpdateForUserAsync(id, dto, 0, true, cancellationToken);
    }

    public async Task<PropertyDto> UpdateForUserAsync(int id, PropertyCreateDto dto, int actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        Validate(dto);

        var repo = unitOfWork.Repository<Property>();
        var property = await repo.Query()
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .Include(x => x.PropertyMetroStations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (property is null) throw new KeyNotFoundException("Property not found.");
        if (property.OwnerUserId != actorUserId)
        {
            throw new UnauthorizedAccessException("You can edit only your own property.");
        }

        property.Price = dto.Price;
        property.RoomsCount = dto.RoomsCount;
        property.Area = dto.Area;
        property.Floor = dto.Floor;
        property.HasRepair = dto.HasRepair;
        property.HasFurniture = dto.HasFurniture;
        property.PropertyType = dto.PropertyType;
        property.ListingType = dto.ListingType;
        property.CityId = dto.CityId;
        property.DistrictId = dto.DistrictId;
        property.SettlementId = dto.SettlementId;

        property.Images.Clear();
        foreach (var url in dto.ImageUrls) property.Images.Add(new PropertyImage { Url = url });

        property.Translations.Clear();
        foreach (var translation in dto.Translations)
        {
            property.Translations.Add(new PropertyTranslation
            {
                LanguageCode = translation.Key,
                Title = translation.Value.Title,
                Description = translation.Value.Description
            });
        }

        property.PropertyMetroStations.Clear();
        foreach (var metroId in dto.MetroStationIds.Distinct())
        {
            property.PropertyMetroStations.Add(new PropertyMetroStation { MetroStationId = metroId, PropertyId = property.Id });
        }

        repo.Update(property);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(property.Id, "en", cancellationToken))!;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await DeleteForUserAsync(id, 0, true, cancellationToken);
    }

    public async Task DeleteForUserAsync(int id, int actorUserId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var repo = unitOfWork.Repository<Property>();
        var entity = await repo.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new KeyNotFoundException("Property not found.");
        if (!isAdmin && entity.OwnerUserId != actorUserId)
        {
            throw new UnauthorizedAccessException("You can delete only your own property.");
        }

        repo.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private PropertyDto MapWithTranslation(Property property, string language)
    {
        var dto = mapper.Map<PropertyDto>(property);
        var translation = property.Translations.FirstOrDefault(x => x.LanguageCode == language)
            ?? property.Translations.FirstOrDefault(x => x.LanguageCode == "en");

        return new PropertyDto
        {
            Id = dto.Id,
            OwnerUserId = dto.OwnerUserId,
            Title = translation?.Title ?? string.Empty,
            Description = translation?.Description ?? string.Empty,
            Price = dto.Price,
            RoomsCount = dto.RoomsCount,
            Area = dto.Area,
            Floor = dto.Floor,
            HasRepair = dto.HasRepair,
            HasFurniture = dto.HasFurniture,
            PropertyType = dto.PropertyType,
            ListingType = dto.ListingType,
            CityId = dto.CityId,
            DistrictId = dto.DistrictId,
            SettlementId = dto.SettlementId,
            MetroStationIds = dto.MetroStationIds,
            ImageUrls = dto.ImageUrls
        };
    }

    private static string NormalizeLanguage(string? acceptLanguage)
    {
        var lang = acceptLanguage?.Split(',').FirstOrDefault()?.Trim().ToLowerInvariant();
        return lang is "ru" or "az" ? lang : "en";
    }

    private static void Validate(PropertyCreateDto dto)
    {
        if (dto.Price <= 0) throw new ArgumentException("Price must be greater than zero.");
        if (dto.RoomsCount <= 0) throw new ArgumentException("RoomsCount must be greater than zero.");
        if (dto.Area <= 0) throw new ArgumentException("Area must be greater than zero.");
        if (dto.Translations.Count == 0) throw new ArgumentException("At least one translation is required.");
        if (dto.ImageUrls.Count > 10) throw new ArgumentException("Maximum 10 images are allowed.");
    }
}
