using BinaInsaat.Models.Properties;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate.BLL.DTOs.Property;
using RealEstate.BLL.Services.Interfaces;

namespace BinaInsaat.Controllers;

public sealed class PropertiesController(IPropertyService propertyService) : Controller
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

    private static readonly Dictionary<int, string> Districts = new()
    {
        { 101, "Насиминский" },
        { 102, "Наримановский" },
        { 103, "Ясамальский" },
        { 104, "Сабаильский" },
        { 105, "Хатаинский" },
        { 106, "Бинагадинский" },
        { 107, "Низаминский" }
    };

    private static readonly Dictionary<int, string> MetroStations = new()
    {
        { 301, "28 May" },
        { 302, "Sahil" },
        { 303, "Icherisheher" },
        { 304, "Nariman Narimanov" },
        { 305, "Elmler Akademiyasi" }
    };

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? cityId, decimal? priceMin, decimal? priceMax, CancellationToken cancellationToken)
    {
        var filter = new PropertyFilterDto
        {
            SearchTerm = search,
            CityId = cityId,
            PriceMin = priceMin,
            PriceMax = priceMax,
            PageSize = 24
        };

        var properties = await propertyService.GetAllAsync(filter, "en", cancellationToken);

        var vm = new PropertyIndexViewModel
        {
            Search = search,
            CityId = cityId,
            PriceMin = priceMin,
            PriceMax = priceMax,
            Cities = Cities.Select(x => new SelectListItem(x.Value, x.Key.ToString(), cityId == x.Key)),
            Properties = properties.Select(MapToCard).ToArray()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var property = await propertyService.GetByIdAsync(id, "en", cancellationToken);
        if (property is null)
        {
            return NotFound();
        }

        var vm = new PropertyDetailsViewModel
        {
            Id = property.Id,
            Title = property.Title,
            Description = property.Description,
            Price = property.Price,
            Area = property.Area,
            RoomsCount = property.RoomsCount,
            Floor = property.Floor,
            HasRepair = property.HasRepair,
            HasFurniture = property.HasFurniture,
            City = Cities.GetValueOrDefault(property.CityId, "Не указан"),
            District = property.DistrictId.HasValue ? Districts.GetValueOrDefault(property.DistrictId.Value, "Не указан") : "Не указан",
            MetroStations = property.MetroStationIds.Select(x => MetroStations.GetValueOrDefault(x, "Metro")).ToArray(),
            PropertyType = property.PropertyType.ToString(),
            ListingType = property.ListingType.ToString(),
            Images = property.ImageUrls.Count > 0 ? property.ImageUrls.ToArray() : ["https://placehold.co/1200x700/e9ecef/6c757d?text=No+Image"]
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var property = await propertyService.GetByIdAsync(id, "en", cancellationToken);
        if (property is null)
        {
            return NotFound();
        }

        return View(property);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await propertyService.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private static PropertyCardViewModel MapToCard(PropertyDto property)
    {
        var city = Cities.GetValueOrDefault(property.CityId, "Не указан");
        var district = property.DistrictId.HasValue ? Districts.GetValueOrDefault(property.DistrictId.Value, "Район") : "Район";

        return new PropertyCardViewModel
        {
            Id = property.Id,
            Title = property.Title,
            Description = property.Description,
            Price = property.Price,
            Area = property.Area,
            RoomsCount = property.RoomsCount,
            Address = $"{city}, {district}",
            PropertyType = property.PropertyType.ToString(),
            ListingType = property.ListingType.ToString(),
            ImageUrl = property.ImageUrls.FirstOrDefault() ?? "https://placehold.co/600x400/e9ecef/6c757d?text=No+Image"
        };
    }
}
