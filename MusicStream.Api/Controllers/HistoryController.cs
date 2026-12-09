using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Extensions;

namespace MusicStream.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/history")]
public class HistoryController : ControllerBase
{
    private readonly IInteractionRepository _interactionRepo;
    private readonly ITrackRepository _trackRepo;

    public HistoryController(
        IInteractionRepository interactionRepo,
        ITrackRepository trackRepo)
    {
        _interactionRepo = interactionRepo;
        _trackRepo = trackRepo;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ListenHistoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine()
    {
        var history = await _interactionRepo.GetHistoryAsync(User.GetUserId());
        return Ok(history);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Record([FromBody] AddHistoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var track = await _trackRepo.GetByIdAsync(dto.TrackId);
        if (track is null)
            return NotFound(new { message = "Трек не найден" });

        await _interactionRepo.RecordHistoryAsync(User.GetUserId(), dto.TrackId, dto.IsFullPlay);
        return Ok(new { message = "Прослушивание зафиксировано" });
    }
}
