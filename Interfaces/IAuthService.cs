using WebApplication2.DTOs;


namespace WebApplication2.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(UserDto dto);
    Task<AuthResponse?> LoginAsync(UserDto dto);
    Task<AuthResponse?> RefreshToken(string refreshToken);
}