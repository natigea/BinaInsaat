using RealEstate.Core.Enums;

namespace BinaInsaat.MVC.Localization;

public interface IUiTextService
{
    string this[string key] { get; }
    string TranslatePropertyType(PropertyType type);
    string TranslateListingType(ListingType type);
}
