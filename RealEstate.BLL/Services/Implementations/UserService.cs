using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RealEstate.BLL.DTOs.Auth;
using RealEstate.BLL.Options;
using RealEstate.BLL.Services.Interfaces;
using RealEstate.Core.Entities;
using RealEstate.DAL.Repositories.Interfaces;

namespace RealEstate.BLL.Services.Implementations;

public sealed class UserService(IUnitOfWork unitOfWork, IOptions<JwtOptions> jwtOptions) : IUserService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Email and password are required.");
        }

        var exists = await unitOfWork.Repository<User>()
            .Query()
            .AnyAsync(x => x.Email.ToLower() == dto.Email.ToLower(), cancellationToken);

        if (exists) throw new InvalidOperationException("User already exists.");

        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email.ToLowerInvariant()
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Repository<User>()
            .Query()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == dto.Email.ToLower(), cancellationToken);

        if (user is null) throw new UnauthorizedAccessException("Invalid credentials.");

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        return BuildAuthResponse(user);
    }

    private AuthResponseDto BuildAuthResponse(User user)
    {
        var options = jwtOptions.Value;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            options.Issuer,
            options.Audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(options.ExpireMinutes),
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            UserId = user.Id,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}
