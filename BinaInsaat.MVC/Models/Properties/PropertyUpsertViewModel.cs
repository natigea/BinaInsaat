using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate.Core.Enums;

namespace BinaInsaat.MVC.Models.Properties;

public sealed class PropertyUpsertViewModel
{
    public int? Id { get; set; }

    [Display(Name = "Заголовок")]
    [Required(ErrorMessage = "Введите заголовок")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [Required(ErrorMessage = "Введите описание")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Цена (₼)")]
    [Range(1, 1000000000, ErrorMessage = "Некорректная цена")]
    public decimal Price { get; set; }

    [Display(Name = "Комнаты")]
    [Range(1, 100, ErrorMessage = "Некорректное количество комнат")]
    public int RoomsCount { get; set; }

    [Display(Name = "Площадь (м²)")]
    [Range(1, 50000, ErrorMessage = "Некорректная площадь")]
    public decimal Area { get; set; }

    [Display(Name = "Этаж")]
    [Range(0, 300, ErrorMessage = "Некорректный этаж")]
    public int Floor { get; set; }

    [Display(Name = "С ремонтом")]
    public bool HasRepair { get; set; }

    [Display(Name = "С мебелью")]
    public bool HasFurniture { get; set; }

    [Display(Name = "Тип недвижимости")]
    [Required(ErrorMessage = "Выберите тип недвижимости")]
    public PropertyType? PropertyType { get; set; }

    [Display(Name = "Тип объявления")]
    [Required(ErrorMessage = "Выберите тип объявления")]
    public ListingType? ListingType { get; set; }

    [Display(Name = "Город")]
    [Required(ErrorMessage = "Выберите город")]
    public int? CityId { get; set; }

    [Display(Name = "Район")]
    public int? DistrictId { get; set; }

    [Display(Name = "Метро")]
    public List<int> MetroStationIds { get; set; } = [];

    public string? ExistingImageUrls { get; set; }

    [Display(Name = "Фото")]
    public List<IFormFile> ImageFiles { get; set; } = [];

    public IEnumerable<SelectListItem> CityOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> DistrictOptions { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyCollection<LocationOptionViewModel> DistrictItems { get; set; } = Array.Empty<LocationOptionViewModel>();
    public IReadOnlyCollection<LocationOptionViewModel> MetroItems { get; set; } = Array.Empty<LocationOptionViewModel>();
    public IEnumerable<SelectListItem> PropertyTypeOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> ListingTypeOptions { get; set; } = Array.Empty<SelectListItem>();
}
