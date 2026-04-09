using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstate.Core.Enums;

namespace BinaInsaat.Models.Properties;

public sealed class PropertyCreateViewModel
{
    [Display(Name = "Заголовок")]
    [Required(ErrorMessage = "Введите заголовок")]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [Required(ErrorMessage = "Введите описание")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Цена (₼)")]
    [Range(1, 1_000_000_000, ErrorMessage = "Укажите корректную цену")]
    public decimal Price { get; set; }

    [Display(Name = "Количество комнат")]
    [Range(1, 100, ErrorMessage = "Укажите количество комнат")]
    public int RoomsCount { get; set; }

    [Display(Name = "Площадь (м²)")]
    [Range(1, 50_000, ErrorMessage = "Укажите площадь")]
    public decimal Area { get; set; }

    [Display(Name = "Этаж")]
    [Range(0, 300, ErrorMessage = "Укажите этаж")]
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

    [Display(Name = "Изображения")]
    public string? ImageUrlsText { get; set; }

    [Display(Name = "Метро")]
    public string? MetroStationIdsText { get; set; }

    public IEnumerable<SelectListItem> CityOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> DistrictOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> PropertyTypeOptions { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> ListingTypeOptions { get; set; } = Array.Empty<SelectListItem>();
}
