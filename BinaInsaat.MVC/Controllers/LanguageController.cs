using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace BinaInsaat.MVC.Controllers;

public sealed class LanguageController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Set(string culture, string? returnUrl = null)
    {
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "en", "az", "ru" };
        if (!allowed.Contains(culture))
        {
            culture = "ru";
        }

        Response.Cookies.Append(
            CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true });

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Properties");
    }
}
