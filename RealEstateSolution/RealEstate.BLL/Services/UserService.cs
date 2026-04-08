using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RealEstate.BLL.DTOs.User;
using RealEstate.BLL.Interfaces;
using RealEstate.BLL.Options;
using RealEstate.Core.Entities;
using RealEstate.Core.Interfaces;

namespace RealEstate.BLL.Services;

public sealed class UserService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IOptions<JwtOptions> jwtOptions) : IUserService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new ArgumentException("Name, email, and password are required.");
        }

        var usersQuery = unitOfWork.Repository<User>().Query();
        var exists = await usersQuery.AnyAsync(x => x.Email.ToLower() == dto.Email.ToLower(), cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant()
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await unitOfWork.Repository<User>().AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var userDto = mapper.Map<UserDto>(user);
        return new AuthResponseDto
        {
            Token = GenerateToken(user),
            User = userDto
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Repository<User>()
            .Query()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == dto.Email.ToLower(), cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return new AuthResponseDto
        {
            Token = GenerateToken(user),
            User = mapper.Map<UserDto>(user)
        };
    }

    public async Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await unitOfWork.Repository<User>()
            .Query()
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return mapper.Map<IReadOnlyCollection<UserDto>>(users);
    }

    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Repository<User>()
            .Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return user is null ? null : mapper.Map<UserDto>(user);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var repository = unitOfWork.Repository<User>();
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new KeyNotFoundException($"User with id {id} was not found.");
        }

        repository.Delete(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private string GenerateToken(User user)
    {
        var options = jwtOptions.Value;
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(options.ExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
