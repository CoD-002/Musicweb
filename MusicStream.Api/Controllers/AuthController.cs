using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Extensions;
using MusicStream.Api.Models;
using MusicStream.Api.Services;

namespace MusicStream.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IUserRepository userRepo,
        IAuthService authService,
        ILogger<AuthController> logger)
    {
        _userRepo = userRepo;
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var exists = await _userRepo.ExistsByEmailOrUserNameAsync(dto.Email, dto.UserName);
        if (exists)
            return Conflict(new { message = "Пользователь с таким email или логином уже существует" });

        var user = new User
        {
            UserName = dto.UserName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = _authService.HashPassword(dto.Password),
            Role = "User",
            IsBlocked = false
        };

        var created = await _userRepo.CreateAsync(user);
        var token = _authService.GenerateJwtToken(created);

        _logger.LogInformation("Зарегистрирован новый пользователь {Email}", created.Email);

        return CreatedAtAction(nameof(Me), null, new AuthResponseDto
        {
            Token = token,
            User = ToProfile(created)
        });
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userRepo.GetByEmailAsync(dto.Email.Trim());
        if (user is null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Неудачная попытка входа для {Email}", dto.Email);
            return Unauthorized(new { message = "Неверный email или пароль" });
        }

        if (user.IsBlocked)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { message = "Учётная запись заблокирована администратором" });
        }

        var token = _authService.GenerateJwtToken(user);
        _logger.LogInformation("Успешный вход пользователя {Email}", user.Email);

        return Ok(new AuthResponseDto
        {
            Token = token,
            User = ToProfile(user)
        });
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Logout()
    {
        return Ok(new { message = "Выход выполнен" });
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        var user = await _userRepo.GetByIdAsync(User.GetUserId());
        if (user is null)
            return NotFound(new { message = "Пользователь не найден" });

        return Ok(ToProfile(user));
    }

    private static UserProfileDto ToProfile(User user) => new()
    {
        Id = user.Id,
        UserName = user.UserName,
        Email = user.Email,
        Role = user.Role
    };
}
