using System.Globalization;
using RealEstate.Core.Enums;

namespace BinaInsaat.MVC.Localization;

public sealed class UiTextService : IUiTextService
{
    private static readonly IReadOnlyDictionary<string, (string En, string Az, string Ru)> Texts =
        new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Catalog"] = ("Catalog", "Kataloq", "Каталог"),
            ["FooterTagline"] = ("Modern Real Estate Marketplace UI", "Müasir daşınmaz əmlak platforması", "Современный интерфейс маркетплейса недвижимости"),
            ["PostAd"] = ("Post Ad", "Elan yerləşdir", "Подать объявление"),
            ["Login"] = ("Login", "Daxil ol", "Вход"),
            ["Register"] = ("Register", "Qeydiyyat", "Регистрация"),
            ["Logout"] = ("Logout", "Çıxış", "Выйти"),
            ["WelcomeSearchTitle"] = ("Modern real estate search", "Müasir daşınmaz əmlak axtarışı", "Современный поиск недвижимости"),
            ["WelcomeSearchSubtitle"] = ("Filter, sort and browse listings quickly.", "Filtr, çeşidlə və elanları rahat izləyin.", "Фильтры, сортировка и удобный просмотр объявлений."),
            ["Filters"] = ("Filters", "Filtrlər", "Фильтры"),
            ["Search"] = ("Search", "Axtarış", "Поиск"),
            ["SearchPlaceholder"] = ("Title or description", "Başlıq və ya təsvir", "Название или описание"),
            ["City"] = ("City", "Şəhər", "Город"),
            ["District"] = ("District", "Rayon", "Район"),
            ["SelectDistrict"] = ("Select district", "Rayon seçin", "Выберите район"),
            ["AllCities"] = ("All cities", "Bütün şəhərlər", "Все города"),
            ["PropertyType"] = ("Property type", "Əmlak növü", "Тип недвижимости"),
            ["AllPropertyTypes"] = ("All types", "Bütün növlər", "Все типы"),
            ["ListingType"] = ("Listing type", "Elan növü", "Тип объявления"),
            ["AllListingTypes"] = ("All listings", "Bütün elan növləri", "Все варианты"),
            ["Rooms"] = ("Rooms", "Otaq", "Комнаты"),
            ["NearestMetro"] = ("Nearest metro", "Yaxın metro", "Ближайшее метро"),
            ["AnyMetro"] = ("Any metro", "İstənilən metro", "Любое метро"),
            ["PriceFrom"] = ("Price from", "Qiymət min", "Цена от"),
            ["PriceTo"] = ("Price to", "Qiymət max", "Цена до"),
            ["Price"] = ("Price", "Qiymət", "Цена"),
            ["Sort"] = ("Sort", "Sıralama", "Сортировка"),
            ["Apply"] = ("Apply", "Tətbiq et", "Применить"),
            ["Reset"] = ("Reset", "Sıfırla", "Сброс"),
            ["Results"] = ("results", "nəticə", "результатов"),
            ["NoResults"] = ("No listings found for selected filters.", "Seçilmiş filtrlərə uyğun elan tapılmadı.", "По текущим фильтрам объявления не найдены."),
            ["Back"] = ("Back", "Geri", "Назад"),
            ["Forward"] = ("Next", "Növbəti", "Вперёд"),
            ["Details"] = ("Details", "Ətraflı", "Подробнее"),
            ["Edit"] = ("Edit", "Redaktə", "Редактировать"),
            ["Delete"] = ("Delete", "Sil", "Удалить"),
            ["DeleteConfirm"] = ("Delete listing?", "Elan silinsin?", "Удалить объявление?"),
            ["ToList"] = ("To list", "Siyahıya", "К списку"),
            ["Description"] = ("Description", "Təsvir", "Описание"),
            ["Title"] = ("Title", "Başlıq", "Заголовок"),
            ["Area"] = ("Area", "Sahə", "Площадь"),
            ["Floor"] = ("Floor", "Mərtəbə", "Этаж"),
            ["HasRepair"] = ("Renovated", "Təmirli", "Ремонт"),
            ["HasFurniture"] = ("Furnished", "Mebelli", "Мебель"),
            ["Yes"] = ("Yes", "Bəli", "Да"),
            ["No"] = ("No", "Xeyr", "Нет"),
            ["Metro"] = ("Metro", "Metro", "Метро"),
            ["CreateTitle"] = ("Create listing", "Elan yarat", "Добавить объявление"),
            ["CreateSubtitle"] = ("Fill in required fields.", "Vacib sahələri doldurun.", "Заполните все важные поля объявления."),
            ["Publish"] = ("Publish", "Yerləşdir", "Опубликовать"),
            ["Save"] = ("Save", "Yadda saxla", "Сохранить"),
            ["Cancel"] = ("Cancel", "Ləğv et", "Отмена"),
            ["UploadImages"] = ("Upload images", "Şəkil yüklə", "Загрузить фото"),
            ["UploadImagesHint"] = ("Select images from your device.", "Cihazdan şəkillər seçin.", "Выберите фото с устройства."),
            ["LoginTitle"] = ("Login", "Daxil ol", "Вход"),
            ["RegisterTitle"] = ("Register", "Qeydiyyat", "Регистрация"),
            ["Name"] = ("Name", "Ad", "Имя"),
            ["Password"] = ("Password", "Şifrə", "Пароль"),
            ["ConfirmPassword"] = ("Confirm password", "Şifrəni təsdiqlə", "Подтвердите пароль"),
            ["DontHaveAccount"] = ("No account?", "Hesabınız yoxdur?", "Нет аккаунта?"),
            ["HaveAccount"] = ("Already have an account?", "Hesabınız var?", "Уже есть аккаунт?"),
            ["CreateAccount"] = ("Create account", "Hesab yarat", "Создать аккаунт"),
            ["SignIn"] = ("Sign in", "Daxil ol", "Войти"),
            ["CreatedSuccess"] = ("Listing created successfully.", "Elan uğurla yaradıldı.", "Объявление успешно создано."),
            ["UpdatedSuccess"] = ("Listing updated successfully.", "Elan uğurla yeniləndi.", "Объявление обновлено."),
            ["DeletedSuccess"] = ("Listing deleted.", "Elan silindi.", "Объявление удалено."),
            ["ActionFailed"] = ("Action failed.", "Əməliyyat alınmadı.", "Не удалось выполнить действие."),
            ["NotFound"] = ("Listing not found.", "Elan tapılmadı.", "Объявление не найдено."),
            ["SortCreatedDesc"] = ("Newest first", "Yenilər əvvəl", "Новые сначала"),
            ["SortPriceAsc"] = ("Price: low to high", "Qiymət: artan", "Цена: по возрастанию"),
            ["SortPriceDesc"] = ("Price: high to low", "Qiymət: azalan", "Цена: по убыванию"),
            ["SortAreaAsc"] = ("Area: low to high", "Sahə: artan", "Площадь: по возрастанию"),
            ["SortAreaDesc"] = ("Area: high to low", "Sahə: azalan", "Площадь: по убыванию")
        };

    public string this[string key] => Translate(key);

    public string TranslatePropertyType(PropertyType type)
    {
        return type switch
        {
            PropertyType.Apartment => this["TypeApartment"],
            PropertyType.House => this["TypeHouse"],
            PropertyType.Land => this["TypeLand"],
            PropertyType.Garage => this["TypeGarage"],
            PropertyType.Office => this["TypeOffice"],
            PropertyType.Object => this["TypeObject"],
            _ => type.ToString()
        };
    }

    public string TranslateListingType(ListingType type)
    {
        return type switch
        {
            ListingType.Sale => this["ListingSale"],
            ListingType.Rent => this["ListingRent"],
            ListingType.Purchase => this["ListingPurchase"],
            _ => type.ToString()
        };
    }

    private string Translate(string key)
    {
        if (key.Equals("TypeApartment", StringComparison.OrdinalIgnoreCase)) return Pick("Apartment", "Mənzil", "Квартира");
        if (key.Equals("TypeHouse", StringComparison.OrdinalIgnoreCase)) return Pick("House", "Ev", "Дом");
        if (key.Equals("TypeLand", StringComparison.OrdinalIgnoreCase)) return Pick("Land", "Sahə", "Участок");
        if (key.Equals("TypeGarage", StringComparison.OrdinalIgnoreCase)) return Pick("Garage", "Qaraj", "Гараж");
        if (key.Equals("TypeOffice", StringComparison.OrdinalIgnoreCase)) return Pick("Office", "Ofis", "Офис");
        if (key.Equals("TypeObject", StringComparison.OrdinalIgnoreCase)) return Pick("Object", "Obyekt", "Объект");
        if (key.Equals("ListingSale", StringComparison.OrdinalIgnoreCase)) return Pick("Sale", "Satış", "Продажа");
        if (key.Equals("ListingRent", StringComparison.OrdinalIgnoreCase)) return Pick("Rent", "Kirayə", "Снять");
        if (key.Equals("ListingPurchase", StringComparison.OrdinalIgnoreCase)) return Pick("Demand", "Alış elan", "Покупка");

        if (!Texts.TryGetValue(key, out var value))
        {
            return key;
        }

        return Pick(value.En, value.Az, value.Ru);
    }

    private static string Pick(string en, string az, string ru)
    {
        var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return culture switch
        {
            "az" => az,
            "ru" => ru,
            _ => en
        };
    }
}
