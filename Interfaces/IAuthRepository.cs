using WebApplication2.Models;

namespace WebApplication2.Interfaces;

public interface IAuthRepository
{
    Task<bool> UserExistsAsync(string username);
    Task<User?> GetByUserNameAsync(string username);
    Task AddUserAsync(User user);
    Task <RefreshToken?> GetRefreshTokenAsync(string refreshToken);
    Task AddRefreshTokenAsync(RefreshToken refreshToken);
    Task SaveChangesAsync();
}