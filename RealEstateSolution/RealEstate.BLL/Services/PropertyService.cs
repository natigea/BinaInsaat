using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RealEstate.BLL.DTOs.Common;
using RealEstate.BLL.DTOs.Property;
using RealEstate.BLL.Interfaces;
using RealEstate.Core.Entities;
using RealEstate.Core.Interfaces;

namespace RealEstate.BLL.Services;

public sealed class PropertyService(IUnitOfWork unitOfWork, IMapper mapper) : IPropertyService
{
    private static readonly HashSet<string> SupportedLanguages = ["en", "ru", "az"];

    public async Task<PagedResultDto<PropertyDto>> GetAllAsync(PropertyFilterDto filter, string languageCode, CancellationToken cancellationToken = default)
    {
        ValidateFilter(filter);
        var lang = NormalizeLanguage(languageCode);

        var query = unitOfWork.Repository<Property>()
            .Query()
            .AsNoTracking()
            .Include(x => x.PropertyType)
            .Include(x => x.ListingType)
            .Include(x => x.City).ThenInclude(x => x.Translations)
            .Include(x => x.MetroStation).ThenInclude(x => x!.Translations)
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .AsQueryable();

        query = ApplyFilters(query, filter);
        query = ApplySorting(query, filter.Sort);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PropertyDto>
        {
            Items = items.Select(x => MapProperty(x, lang)).ToArray(),
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PropertyDto?> GetByIdAsync(int id, string languageCode, CancellationToken cancellationToken = default)
    {
        var lang = NormalizeLanguage(languageCode);

        var entity = await unitOfWork.Repository<Property>()
            .Query()
            .AsNoTracking()
            .Include(x => x.PropertyType)
            .Include(x => x.ListingType)
            .Include(x => x.City).ThenInclude(x => x.Translations)
            .Include(x => x.MetroStation).ThenInclude(x => x!.Translations)
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null ? null : MapProperty(entity, lang);
    }

    public async Task<PropertyDto> CreateAsync(CreatePropertyDto dto, CancellationToken cancellationToken = default)
    {
        ValidateProperty(dto);

        var entity = new Property
        {
            Price = dto.Price,
            RoomsCount = dto.RoomsCount,
            Area = dto.Area,
            Floor = dto.Floor,
            HasRepair = dto.HasRepair,
            HasFurniture = dto.HasFurniture,
            District = dto.District,
            PropertyTypeId = dto.PropertyTypeId,
            ListingTypeId = dto.ListingTypeId,
            CityId = dto.CityId,
            MetroStationId = dto.MetroStationId,
            Title = dto.Translations.FirstOrDefault(x => x.LanguageCode == "en")?.Title ?? dto.Translations.First().Title,
            Description = dto.Translations.FirstOrDefault(x => x.LanguageCode == "en")?.Description ?? dto.Translations.First().Description,
            Images = dto.ImageUrls.Select(url => new Image { Url = url }).ToList(),
            Translations = dto.Translations.Select(x => new PropertyTranslation
            {
                LanguageCode = NormalizeLanguage(x.LanguageCode),
                Title = x.Title,
                Description = x.Description
            }).ToList()
        };

        await unitOfWork.Repository<Property>().AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(entity.Id, "en", cancellationToken))!;
    }

    public async Task<PropertyDto> UpdateAsync(int id, UpdatePropertyDto dto, CancellationToken cancellationToken = default)
    {
        ValidateProperty(dto);

        var repository = unitOfWork.Repository<Property>();
        var entity = await repository.Query()
            .Include(x => x.Images)
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException($"Property with id {id} was not found.");
        }

        entity.Price = dto.Price;
        entity.RoomsCount = dto.RoomsCount;
        entity.Area = dto.Area;
        entity.Floor = dto.Floor;
        entity.HasRepair = dto.HasRepair;
        entity.HasFurniture = dto.HasFurniture;
        entity.District = dto.District;
        entity.PropertyTypeId = dto.PropertyTypeId;
        entity.ListingTypeId = dto.ListingTypeId;
        entity.CityId = dto.CityId;
        entity.MetroStationId = dto.MetroStationId;

        entity.Images.Clear();
        foreach (var imageUrl in dto.ImageUrls)
        {
            entity.Images.Add(new Image { Url = imageUrl });
        }

        entity.Translations.Clear();
        foreach (var translation in dto.Translations)
        {
            entity.Translations.Add(new PropertyTranslation
            {
                LanguageCode = NormalizeLanguage(translation.LanguageCode),
                Title = translation.Title,
                Description = translation.Description
            });
        }

        var enTranslation = entity.Translations.FirstOrDefault(x => x.LanguageCode == "en") ?? entity.Translations.First();
        entity.Title = enTranslation.Title;
        entity.Description = enTranslation.Description;

        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(id, "en", cancellationToken))!;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var repository = unitOfWork.Repository<Property>();
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException($"Property with id {id} was not found.");
        }

        repository.Delete(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Property> ApplyFilters(IQueryable<Property> query, PropertyFilterDto filter)
    {
        if (filter.PriceMin.HasValue)
        {
            query = query.Where(x => x.Price >= filter.PriceMin.Value);
        }

        if (filter.PriceMax.HasValue)
        {
            query = query.Where(x => x.Price <= filter.PriceMax.Value);
        }

        if (filter.RoomsCount.HasValue)
        {
            query = query.Where(x => x.RoomsCount == filter.RoomsCount.Value);
        }

        if (filter.CityId.HasValue)
        {
            query = query.Where(x => x.CityId == filter.CityId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.District))
        {
            query = query.Where(x => x.District != null && x.District.ToLower().Contains(filter.District.ToLower()));
        }

        if (filter.MetroStationId.HasValue)
        {
            query = query.Where(x => x.MetroStationId == filter.MetroStationId.Value);
        }

        if (filter.AreaMin.HasValue)
        {
            query = query.Where(x => x.Area >= filter.AreaMin.Value);
        }

        if (filter.AreaMax.HasValue)
        {
            query = query.Where(x => x.Area <= filter.AreaMax.Value);
        }

        if (filter.Floor.HasValue)
        {
            query = query.Where(x => x.Floor == filter.Floor.Value);
        }

        if (filter.HasRepair.HasValue)
        {
            query = query.Where(x => x.HasRepair == filter.HasRepair.Value);
        }

        if (filter.HasFurniture.HasValue)
        {
            query = query.Where(x => x.HasFurniture == filter.HasFurniture.Value);
        }

        if (filter.PropertyTypeId.HasValue)
        {
            query = query.Where(x => x.PropertyTypeId == filter.PropertyTypeId.Value);
        }

        if (filter.ListingTypeId.HasValue)
        {
            query = query.Where(x => x.ListingTypeId == filter.ListingTypeId.Value);
        }

        return query;
    }

    private static IQueryable<Property> ApplySorting(IQueryable<Property> query, string? sort)
        => (sort ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "price_asc" => query.OrderBy(x => x.Price),
            "price_desc" => query.OrderByDescending(x => x.Price),
            "area_asc" => query.OrderBy(x => x.Area),
            "area_desc" => query.OrderByDescending(x => x.Area),
            "createdat_asc" => query.OrderBy(x => x.CreatedAt),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

    private static PropertyDto MapProperty(Property entity, string languageCode)
    {
        var translation = entity.Translations.FirstOrDefault(x => x.LanguageCode == languageCode)
            ?? entity.Translations.FirstOrDefault(x => x.LanguageCode == "en");

        var cityTranslation = entity.City.Translations.FirstOrDefault(x => x.LanguageCode == languageCode)
            ?? entity.City.Translations.FirstOrDefault(x => x.LanguageCode == "en");

        var metroTranslation = entity.MetroStation?.Translations.FirstOrDefault(x => x.LanguageCode == languageCode)
            ?? entity.MetroStation?.Translations.FirstOrDefault(x => x.LanguageCode == "en");

        return new PropertyDto
        {
            Id = entity.Id,
            Title = translation?.Title ?? entity.Title,
            Description = translation?.Description ?? entity.Description,
            Price = entity.Price,
            RoomsCount = entity.RoomsCount,
            Area = entity.Area,
            Floor = entity.Floor,
            HasRepair = entity.HasRepair,
            HasFurniture = entity.HasFurniture,
            District = entity.District,
            PropertyTypeId = entity.PropertyTypeId,
            PropertyTypeName = entity.PropertyType.Name,
            ListingTypeId = entity.ListingTypeId,
            ListingTypeName = entity.ListingType.Name,
            CityId = entity.CityId,
            CityName = cityTranslation?.Name ?? entity.City.Name,
            MetroStationId = entity.MetroStationId,
            MetroStationName = metroTranslation?.Name ?? entity.MetroStation?.Name,
            ImageUrls = entity.Images.Select(x => x.Url).ToArray(),
            CreatedAt = entity.CreatedAt
        };
    }

    private static string NormalizeLanguage(string? languageCode)
    {
        var code = languageCode?.Split(',').FirstOrDefault()?.Trim().ToLowerInvariant();
        return code is not null && SupportedLanguages.Contains(code) ? code : "en";
    }

    private static void ValidateFilter(PropertyFilterDto filter)
    {
        if (filter.Page <= 0)
        {
            throw new ArgumentException("Page must be greater than 0.");
        }

        if (filter.PageSize is <= 0 or > 100)
        {
            throw new ArgumentException("PageSize must be between 1 and 100.");
        }

        if (filter.PriceMin.HasValue && filter.PriceMax.HasValue && filter.PriceMin > filter.PriceMax)
        {
            throw new ArgumentException("PriceMin cannot be greater than PriceMax.");
        }
    }

    private static void ValidateProperty(CreatePropertyDto dto)
    {
        if (dto.Price <= 0)
        {
            throw new ArgumentException("Price must be greater than zero.");
        }

        if (dto.RoomsCount <= 0)
        {
            throw new ArgumentException("RoomsCount must be greater than zero.");
        }

        if (dto.Area <= 0)
        {
            throw new ArgumentException("Area must be greater than zero.");
        }

        if (dto.Translations.Count == 0)
        {
            throw new ArgumentException("At least one translation is required.");
        }
    }
}
