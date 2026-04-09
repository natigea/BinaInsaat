namespace BinaInsaat.MVC.Models.Api.Auth;

public sealed class LoginApiDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
