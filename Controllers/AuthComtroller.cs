using Microsoft.AspNetCore.Mvc;
using WebApplication2.DTOs;
using WebApplication2.Interfaces;

namespace WebApplication2.Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        return Ok(result);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(UserDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return Ok(result);
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
    {
        var result = await _authService.RefreshToken(request.RefreshToken);
        return Ok(result);
    }
}