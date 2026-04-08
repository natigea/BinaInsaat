namespace RealEstate.BLL.DTOs.User;

public sealed class LoginUserDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
