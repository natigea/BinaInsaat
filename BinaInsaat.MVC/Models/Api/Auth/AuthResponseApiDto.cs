namespace BinaInsaat.MVC.Models.Api.Auth;

public sealed class AuthResponseApiDto
{
    public string Token { get; init; } = string.Empty;
    public int UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
}
