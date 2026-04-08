using Microsoft.AspNetCore.Mvc;

namespace BinaInsaat.Controllers;

public sealed class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login() => View();

    [HttpGet]
    public IActionResult Register() => View();
}
