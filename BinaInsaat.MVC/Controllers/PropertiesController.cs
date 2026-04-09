using BinaInsaat.MVC.Models.Api.Properties;
using BinaInsaat.MVC.Models.Properties;
using BinaInsaat.MVC.Services.Interfaces;
using BinaInsaat.MVC.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate.Core.Enums;
using System.Globalization;
using System.Security.Claims;

namespace BinaInsaat.MVC.Controllers;

public sealed class PropertiesController(IPropertyApiClient propertyApiClient, IWebHostEnvironment webHostEnvironment, IUiTextService uiText) : Controller
{
    private static readonly Dictionary<int, string> Cities = new()
    {
        { 1, "Баку" },
        { 2, "Гянджа" },
        { 3, "Сумгаит" },
        { 4, "Ленкорань" },
        { 5, "Шеки" },
        { 6, "Габала" },
        { 7, "Нахчыван" }
    };

    private static readonly IReadOnlyCollection<LocationOptionViewModel> Districts =
    [
        new() { Id = 101, CityId = 1, Name = "Насиминский" },
        new() { Id = 102, CityId = 1, Name = "Наримановский" },
        new() { Id = 103, CityId = 1, Name = "Ясамальский" },
        new() { Id = 104, CityId = 1, Name = "Сабаильский" },
        new() { Id = 105, CityId = 1, Name = "Хатаинский" },
        new() { Id = 106, CityId = 1, Name = "Бинагадинский" },
        new() { Id = 107, CityId = 1, Name = "Низаминский" },
        new() { Id = 201, CityId = 2, Name = "Кяпаз" },
        new() { Id = 202, CityId = 2, Name = "Низами (Гянджа)" },
        new() { Id = 301, CityId = 3, Name = "9-й микрорайон" },
        new() { Id = 302, CityId = 3, Name = "13-й микрорайон" }
    ];

    private static readonly IReadOnlyCollection<LocationOptionViewModel> MetroStations =
    [
        new() { Id = 301, CityId = 1, Name = "28 May" },
        new() { Id = 302, CityId = 1, Name = "Sahil" },
        new() { Id = 303, CityId = 1, Name = "Icherisheher" },
        new() { Id = 304, CityId = 1, Name = "Nariman Narimanov" },
        new() { Id = 305, CityId = 1, Name = "Elmler Akademiyasi" }
    ];

    private static readonly IReadOnlyDictionary<int, string> DistrictNames = Districts.ToDictionary(x => x.Id, x => x.Name);
    private static readonly IReadOnlyDictionary<int, string> MetroNames = MetroStations.ToDictionary(x => x.Id, x => x.Name);

    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, int? cityId, int? metroStationId, int? roomsCount, decimal? priceMin, decimal? priceMax, PropertyType? propertyType, ListingType? listingType, string? sortBy, int page = 1, int pageSize = 9, CancellationToken cancellationToken = default)
    {
        var filter = new PropertyFilterApiDto
        {
            SearchTerm = searchTerm,
            CityId = cityId,
            MetroStationId = metroStationId,
            RoomsCount = roomsCount,
            PriceMin = priceMin,
            PriceMax = priceMax,
            PropertyType = propertyType,
            ListingType = listingType,
            SortBy = string.IsNullOrWhiteSpace(sortBy) ? "created_desc" : sortBy,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize is < 1 or > 60 ? 9 : pageSize
        };

        var response = await propertyApiClient.GetAllAsync(filter, cancellationToken);
        if (!response.Success)
        {
            TempData["ErrorMessage"] = response.ErrorMessage;
            return View(BuildIndexViewModel(filter, []));
        }

        var items = response.Value!
            .Select(MapToListItem)
            .ToArray();

        var vm = BuildIndexViewModel(filter, items);
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var response = await propertyApiClient.GetByIdAsync(id, cancellationToken);
        if (!response.Success || response.Value is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? uiText["NotFound"];
            return RedirectToAction(nameof(Index));
        }

        return View(MapToDetails(response.Value));
    }

    [HttpGet]
    [Authorize]
    public IActionResult Create()
    {
        return View(BuildUpsertViewModel(new PropertyUpsertViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(PropertyUpsertViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(BuildUpsertViewModel(model));
        }

        var dto = await MapToCreateApiDtoAsync(model, cancellationToken);
        var response = await propertyApiClient.CreateAsync(dto, cancellationToken);

        if (!response.Success || response.Value is null)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? uiText["ActionFailed"]);
            return View(BuildUpsertViewModel(model));
        }

        TempData["SuccessMessage"] = uiText["CreatedSuccess"];
        return RedirectToAction(nameof(Details), new { id = response.Value.Id });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var response = await propertyApiClient.GetByIdAsync(id, cancellationToken);
        if (!response.Success || response.Value is null)
        {
            TempData["ErrorMessage"] = response.ErrorMessage ?? uiText["NotFound"];
            return RedirectToAction(nameof(Index));
        }

        if (!CanManage(response.Value))
        {
            TempData["ErrorMessage"] = uiText["ActionFailed"];
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(BuildUpsertViewModel(MapToUpsert(response.Value)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int id, PropertyUpsertViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(BuildUpsertViewModel(model));
        }

        var ownerProbe = await propertyApiClient.GetByIdAsync(id, cancellationToken);
        if (!ownerProbe.Success || ownerProbe.Value is null || !CanManage(ownerProbe.Value))
        {
            TempData["ErrorMessage"] = uiText["ActionFailed"];
            return RedirectToAction(nameof(Details), new { id });
        }

        var dto = await MapToCreateApiDtoAsync(model, cancellationToken);
        var response = await propertyApiClient.UpdateAsync(id, dto, cancellationToken);

        if (!response.Success || response.Value is null)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? uiText["ActionFailed"]);
            return View(BuildUpsertViewModel(model));
        }

        TempData["SuccessMessage"] = uiText["UpdatedSuccess"];
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var ownerProbe = await propertyApiClient.GetByIdAsync(id, cancellationToken);
        if (!ownerProbe.Success || ownerProbe.Value is null || !CanManage(ownerProbe.Value))
        {
            TempData["ErrorMessage"] = uiText["ActionFailed"];
            return RedirectToAction(nameof(Index));
        }

        var response = await propertyApiClient.DeleteAsync(id, cancellationToken);
        TempData[response.Success ? "SuccessMessage" : "ErrorMessage"] = response.Success
            ? uiText["DeletedSuccess"]
            : response.ErrorMessage ?? uiText["ActionFailed"];

        return RedirectToAction(nameof(Index));
    }

    private PropertyIndexViewModel BuildIndexViewModel(PropertyFilterApiDto filter, IReadOnlyCollection<PropertyListItemViewModel> items)
    {
        return new PropertyIndexViewModel
        {
            SearchTerm = filter.SearchTerm,
            CityId = filter.CityId,
            MetroStationId = filter.MetroStationId,
            RoomsCount = filter.RoomsCount,
            PriceMin = filter.PriceMin,
            PriceMax = filter.PriceMax,
            PropertyType = filter.PropertyType,
            ListingType = filter.ListingType,
            Page = filter.Page,
            PageSize = filter.PageSize,
            SortBy = filter.SortBy,
            Items = items,
            HasNextPage = items.Count == filter.PageSize,
            CityOptions = Cities.Select(x => new SelectListItem(x.Value, x.Key.ToString(), filter.CityId == x.Key)),
            MetroOptions = MetroStations
                .Where(x => !filter.CityId.HasValue || x.CityId == filter.CityId.Value)
                .Select(x => new SelectListItem(x.Name, x.Id.ToString(), filter.MetroStationId == x.Id)),
            PropertyTypeOptions = Enum.GetValues<PropertyType>()
                .Select(x => new SelectListItem(uiText.TranslatePropertyType(x), ((int)x).ToString(), filter.PropertyType == x)),
            ListingTypeOptions = Enum.GetValues<ListingType>()
                .Where(x => x != ListingType.Purchase)
                .Select(x => new SelectListItem(uiText.TranslateListingType(x), ((int)x).ToString(), filter.ListingType == x)),
            SortOptions = new[]
            {
                new SelectListItem(uiText["SortCreatedDesc"], "created_desc", filter.SortBy == "created_desc"),
                new SelectListItem(uiText["SortPriceAsc"], "price_asc", filter.SortBy == "price_asc"),
                new SelectListItem(uiText["SortPriceDesc"], "price_desc", filter.SortBy == "price_desc"),
                new SelectListItem(uiText["SortAreaAsc"], "area_asc", filter.SortBy == "area_asc"),
                new SelectListItem(uiText["SortAreaDesc"], "area_desc", filter.SortBy == "area_desc")
            }
        };
    }

    private PropertyListItemViewModel MapToListItem(PropertyApiDto dto)
    {
        var cityName = Cities.GetValueOrDefault(dto.CityId, $"Город #{dto.CityId}");
        var districtName = dto.DistrictId.HasValue
            ? DistrictNames.GetValueOrDefault(dto.DistrictId.Value, $"Район #{dto.DistrictId.Value}")
            : "Район не указан";

        return new PropertyListItemViewModel
        {
            Id = dto.Id,
            CanManage = CanManage(dto),
            Title = dto.Title,
            Price = dto.Price,
            RoomsCount = dto.RoomsCount,
            Area = dto.Area,
            PropertyType = uiText.TranslatePropertyType(dto.PropertyType),
            ListingType = uiText.TranslateListingType(dto.ListingType),
            Location = $"{cityName}, {districtName}",
            ImageUrl = dto.ImageUrls.FirstOrDefault() ?? "https://placehold.co/800x520/e9ecef/6c757d?text=No+Image"
        };
    }

    private PropertyDetailsViewModel MapToDetails(PropertyApiDto dto)
    {
        var cityName = Cities.GetValueOrDefault(dto.CityId, $"Город #{dto.CityId}");
        var districtName = dto.DistrictId.HasValue
            ? DistrictNames.GetValueOrDefault(dto.DistrictId.Value, $"Район #{dto.DistrictId.Value}")
            : "Район не указан";

        return new PropertyDetailsViewModel
        {
            Id = dto.Id,
            CanManage = CanManage(dto),
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            RoomsCount = dto.RoomsCount,
            Area = dto.Area,
            Floor = dto.Floor,
            HasRepair = dto.HasRepair,
            HasFurniture = dto.HasFurniture,
            PropertyType = uiText.TranslatePropertyType(dto.PropertyType),
            ListingType = uiText.TranslateListingType(dto.ListingType),
            City = cityName,
            District = districtName,
            MetroStations = dto.MetroStationIds.Select(x => MetroNames.GetValueOrDefault(x, $"Metro #{x}")).ToArray(),
            ImageUrls = dto.ImageUrls.Count == 0
                ? ["https://placehold.co/1200x700/e9ecef/6c757d?text=No+Image"]
                : dto.ImageUrls.ToArray()
        };
    }

    private PropertyUpsertViewModel MapToUpsert(PropertyApiDto dto)
    {
        return new PropertyUpsertViewModel
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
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
            MetroStationIds = dto.MetroStationIds.ToList(),
            ExistingImageUrls = string.Join(", ", dto.ImageUrls)
        };
    }

    private async Task<PropertyCreateApiDto> MapToCreateApiDtoAsync(PropertyUpsertViewModel model, CancellationToken cancellationToken)
    {
        var title = model.Title.Trim();
        var description = model.Description.Trim();
        var imageUrls = ParseStringList(model.ExistingImageUrls);

        if (model.Id.HasValue && imageUrls.Count == 0)
        {
            var existingResponse = await propertyApiClient.GetByIdAsync(model.Id.Value, cancellationToken);
            if (existingResponse.Success && existingResponse.Value is not null)
            {
                imageUrls = existingResponse.Value.ImageUrls.ToList();
            }
        }

        var maxUploadCount = Math.Max(0, 10 - imageUrls.Count);
        var uploadedImages = await SaveUploadedFilesAsync(model.ImageFiles, maxUploadCount, cancellationToken);

        imageUrls = imageUrls
            .Concat(uploadedImages)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();

        return new PropertyCreateApiDto
        {
            Price = model.Price,
            RoomsCount = model.RoomsCount,
            Area = model.Area,
            Floor = model.Floor,
            HasRepair = model.HasRepair,
            HasFurniture = model.HasFurniture,
            PropertyType = model.PropertyType!.Value,
            ListingType = model.ListingType!.Value,
            CityId = model.CityId!.Value,
            DistrictId = model.DistrictId,
            MetroStationIds = model.MetroStationIds.Distinct().ToList(),
            ImageUrls = imageUrls,
            Translations = new Dictionary<string, PropertyTranslationPayloadApiDto>
            {
                ["en"] = new() { Title = title, Description = description },
                ["ru"] = new() { Title = title, Description = description },
                ["az"] = new() { Title = title, Description = description }
            }
        };
    }

    private PropertyUpsertViewModel BuildUpsertViewModel(PropertyUpsertViewModel model)
    {
        model.CityOptions = Cities.Select(x => new SelectListItem(x.Value, x.Key.ToString(), model.CityId == x.Key));
        model.DistrictItems = Districts;
        model.MetroItems = MetroStations;
        model.DistrictOptions = Districts
            .Where(x => !model.CityId.HasValue || x.CityId == model.CityId.Value)
            .Select(x => new SelectListItem(x.Name, x.Id.ToString(), model.DistrictId == x.Id));
        model.PropertyTypeOptions = Enum.GetValues<PropertyType>()
            .Select(x => new SelectListItem(uiText.TranslatePropertyType(x), ((int)x).ToString(), model.PropertyType == x));
        model.ListingTypeOptions = Enum.GetValues<ListingType>()
            .Where(x => x != ListingType.Purchase)
            .Select(x => new SelectListItem(uiText.TranslateListingType(x), ((int)x).ToString(), model.ListingType == x));

        return model;
    }

    private static List<string> ParseStringList(string? source)
    {
        if (string.IsNullOrWhiteSpace(source))
        {
            return [];
        }

        return source
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(value => Uri.TryCreate(value, UriKind.Absolute, out _))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private async Task<List<string>> SaveUploadedFilesAsync(IEnumerable<IFormFile> files, int maxCount, CancellationToken cancellationToken)
    {
        var result = new List<string>();
        if (maxCount <= 0)
        {
            return result;
        }

        var root = Path.Combine(webHostEnvironment.WebRootPath, "uploads", "properties");
        Directory.CreateDirectory(root);

        foreach (var file in files.Where(f => f.Length > 0))
        {
            if (result.Count >= maxCount)
            {
                break;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension is not ".jpg" and not ".jpeg" and not ".png" and not ".webp")
            {
                continue;
            }

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(root, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            var absoluteUrl = $"{Request.Scheme}://{Request.Host}/uploads/properties/{fileName}";
            result.Add(absoluteUrl);
        }

        return result;
    }

    private bool CanManage(PropertyApiDto property)
    {
        var actorId = GetCurrentUserIdOrNull();
        return actorId.HasValue && property.OwnerUserId.HasValue && actorId.Value == property.OwnerUserId.Value;
    }

    private int? GetCurrentUserIdOrNull()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value > 0)
        {
            return value;
        }

        return null;
    }
}
