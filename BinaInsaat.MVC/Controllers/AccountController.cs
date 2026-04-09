using System.Security.Claims;
using BinaInsaat.MVC.Localization;
using BinaInsaat.MVC.Models.Account;
using BinaInsaat.MVC.Models.Api.Auth;
using BinaInsaat.MVC.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace BinaInsaat.MVC.Controllers;

public sealed class AccountController(IAuthApiClient authApiClient, IUiTextService uiText) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null, CancellationToken cancellationToken = default)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await authApiClient.LoginAsync(new LoginApiDto
        {
            Email = model.Email.Trim(),
            Password = model.Password
        }, cancellationToken);

        if (!response.Success || response.Value is null)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? uiText["ActionFailed"]);
            return View(model);
        }

        await SignInAsync(response.Value);
        TempData["SuccessMessage"] = uiText["Login"];

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Properties");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await authApiClient.RegisterAsync(new RegisterApiDto
        {
            Name = model.Name.Trim(),
            Email = model.Email.Trim(),
            Password = model.Password
        }, cancellationToken);

        if (!response.Success || response.Value is null)
        {
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? uiText["ActionFailed"]);
            return View(model);
        }

        await SignInAsync(response.Value);
        TempData["SuccessMessage"] = uiText["Register"];
        return RedirectToAction("Index", "Properties");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = uiText["Logout"];
        return RedirectToAction("Index", "Properties");
    }

    private async Task SignInAsync(AuthResponseApiDto authResponse)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, authResponse.UserId.ToString()),
            new(ClaimTypes.Name, authResponse.Email),
            new(ClaimTypes.Email, authResponse.Email),
            new(ClaimTypes.Role, authResponse.Role),
            new("access_token", authResponse.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
        });
    }
}
