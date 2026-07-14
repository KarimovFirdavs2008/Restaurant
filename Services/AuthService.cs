using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.DTOs;
using WebApplication2.Interfaces;
using WebApplication2.Models;

namespace WebApplication2.Services;


public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private  readonly TokenService _tokenService;
        public AuthService(AppDbContext db, TokenService tokenService)
        {
            _db = db;
            _tokenService = tokenService;
        }
        public async Task<string> RegisterAsync(UserDto dto)
        {
            if (await _db.Users.AnyAsync(x=> x.UserName == dto.UserName))
                return ("Username already exists");
            var user = new User
            {
                UserName = dto.UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Admin"
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return "registered";
        }
        public async Task<AuthResponse?> LoginAsync(UserDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.UserName == dto.UserName);
            if (user == null)
                return null;
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;
            var accessToken = _tokenService.CreateToken(user);
            var refreshToken = new RefreshToken()
            {
                Token = _tokenService.GenerateRefreshToken(),
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };
            _db.RefreshTokens.Add(refreshToken);
            await _db.SaveChangesAsync();
            return new AuthResponse()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
            };
        }

        public async Task<AuthResponse?> RefreshToken(string refreshToken)
        {
            var token = await _db.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken);
            if (token == null)
                return null;
            if (!token.IsActive)
                return null;
            token.Revoked = DateTime.UtcNow;
            var accessToken = _tokenService.CreateToken(token.User);
            var newRefreshToken = new RefreshToken
            {
                Token = _tokenService.GenerateRefreshToken(),
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(30),
                UserId = token.UserId
            };
            _db.RefreshTokens.Add(newRefreshToken);
            await _db.SaveChangesAsync();
            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
            };
        }
    }
