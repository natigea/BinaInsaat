using Microsoft.AspNetCore.Mvc.Rendering;

namespace BinaInsaat.Models.Properties;

public sealed class PropertyIndexViewModel
{
    public string? Search { get; init; }
    public int? CityId { get; init; }
    public int? RoomsCount { get; init; }
    public decimal? PriceMin { get; init; }
    public decimal? PriceMax { get; init; }
    public IEnumerable<SelectListItem> Cities { get; init; } = Array.Empty<SelectListItem>();
    public IReadOnlyCollection<PropertyCardViewModel> Properties { get; init; } = Array.Empty<PropertyCardViewModel>();
}
