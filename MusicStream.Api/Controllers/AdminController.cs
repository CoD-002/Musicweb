using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Services;

namespace MusicStream.Api.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly IInteractionRepository _interactionRepo;
    private readonly IJamendoService _jamendoService;

    public AdminController(
        IUserRepository userRepo,
        IInteractionRepository interactionRepo,
        IJamendoService jamendoService)
    {
        _userRepo = userRepo;
        _interactionRepo = interactionRepo;
        _jamendoService = jamendoService;
    }

    [HttpGet("users")]
    [ProducesResponseType(typeof(List<AdminUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userRepo.GetAllAsync();
        var dtos = users.Select(u => new AdminUserDto
        {
            Id = u.Id,
            UserName = u.UserName,
            Email = u.Email,
            Role = u.Role,
            IsBlocked = u.IsBlocked,
            CreatedAt = u.CreatedAt
        }).ToList();

        return Ok(dtos);
    }

    [HttpPut("users/{id:int}/block")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BlockUser(int id, [FromBody] BlockUserDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var updated = await _userRepo.SetBlockedAsync(id, dto.IsBlocked);
        if (!updated)
            return NotFound(new { message = "Пользователь не найден" });

        return Ok(new
        {
            message = dto.IsBlocked ? "Пользователь заблокирован" : "Блокировка снята"
        });
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(AdminStatsDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Stats()
    {
        var stats = await _interactionRepo.GetStatsAsync();
        var (externalRequests, cacheHits) = _jamendoService.GetApiMetrics();
        stats.ExternalApiRequests = externalRequests;
        stats.CacheHits = cacheHits;
        return Ok(stats);
    }
}
