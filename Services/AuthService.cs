using WebApplication2.DTOs;
using WebApplication2.Interfaces;
using WebApplication2.Models;

namespace WebApplication2.Services;


public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private  readonly TokenService _tokenService;
        private  readonly ILogger<AuthService> _logger;
        public AuthService(IAuthRepository repository, TokenService tokenService, ILogger<AuthService> logger)
        {
            _repository = repository;
            _tokenService = tokenService;
            _logger = logger;
        }
        public async Task<string> RegisterAsync(UserDto dto)
        {
            _logger.LogInformation("Регистрация пользователя {UserName}", dto.UserName);
            if (await _repository.UserExistsAsync(dto.UserName))
                return ("Username already exists");
            var user = new User
            {
                UserName = dto.UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User"
            };
            await _repository.AddUserAsync(user);
            await _repository.SaveChangesAsync();
            return "registered";
        }
        public async Task<AuthResponse?> LoginAsync(UserDto dto)
        {
            var user = await _repository.GetByUserNameAsync(dto.UserName);
            if (user == null)
            {
                _logger.LogWarning(
                    "Попытка входа. Пользователь {UserName} не найден",
                    dto.UserName);

                return null;
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning(
                    "Неверный пароль пользователя {UserName}",
                    dto.UserName);

                return null;
            }
            _logger.LogInformation(
                "Пользователь {UserName} успешно вошел в систему",
                dto.UserName);
            var accessToken = _tokenService.CreateToken(user);
            var refreshToken = new RefreshToken
            {
                Token = _tokenService.GenerateRefreshToken(),
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(7),
                UserId = user.Id
            };
            await _repository.AddRefreshTokenAsync(refreshToken);
            await _repository.SaveChangesAsync();
            return new AuthResponse()
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
            };
        }

        public async Task<AuthResponse?> RefreshToken(string refreshToken)
        {
            var token = await _repository.GetRefreshTokenAsync(refreshToken);

            if (token == null || !token.IsActive)
            {
                _logger.LogWarning(
                    "Попытка обновления Access Token с недействительным Refresh Token");

                return null;
            }
            
            token.Revoked = DateTime.UtcNow;
            var accessToken = _tokenService.CreateToken(token.User);
            var newRefreshToken = new RefreshToken
            {
                Token = _tokenService.GenerateRefreshToken(),
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(30),
                UserId = token.UserId
            };
            await _repository.AddRefreshTokenAsync(newRefreshToken);
            await _repository.SaveChangesAsync();
            _logger.LogInformation(
                "Access Token успешно обновлен для пользователя {UserName}",
                token.User.UserName);
            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token,
            };
        }
    }
