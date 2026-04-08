using RealEstate.BLL.DTOs.User;

namespace RealEstate.BLL.Interfaces;

public interface IUserService
{
    Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginUserDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
