using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Interfaces;

namespace WebApplication2.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> UserExistsAsync(string username)
    {
        return _context.Users.AnyAsync(x=>x.UserName == username);
    }

    public Task<User?> GetByUserNameAsync(string username)
    {
        return  _context.Users.FirstOrDefaultAsync(x => x.UserName == username);
    }

    public Task AddUserAsync(User user)
    {
        _context.Users.Add(user);
        return _context.SaveChangesAsync();
    }

    public Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken)
    {
        return _context.RefreshTokens
            .Include(x=>x.User)
            .FirstOrDefaultAsync(x=>x.Token == refreshToken);
           
    }    
    public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
        await  _context.SaveChangesAsync();
    }

    public Task SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}