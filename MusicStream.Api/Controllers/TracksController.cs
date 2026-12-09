using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Extensions;
using MusicStream.Api.Services;

namespace MusicStream.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/tracks")]
public class TracksController : ControllerBase
{
    private readonly IJamendoService _jamendo;
    private readonly ITrackRepository _trackRepo;
    private readonly IInteractionRepository _interactionRepo;
    private readonly IRecommendationService _recommendationService;
    private readonly ILogger<TracksController> _logger;

    public TracksController(
        IJamendoService jamendo,
        ITrackRepository trackRepo,
        IInteractionRepository interactionRepo,
        IRecommendationService recommendationService,
        ILogger<TracksController> logger)
    {
        _jamendo = jamendo;
        _trackRepo = trackRepo;
        _interactionRepo = interactionRepo;
        _recommendationService = recommendationService;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet("search")]
    [ProducesResponseType(typeof(List<TrackDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Search([FromQuery] SearchRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Поиск треков: query={Query}, genre={Genre}, artist={Artist}",
            request.Q, request.Genre, request.Artist);

        var tracks = await _jamendo.SearchAsync(request.Q ?? string.Empty, request.Genre, request.Artist);
        var likedIds = User.Identity?.IsAuthenticated == true
            ? await _interactionRepo.GetLikedTrackIdsAsync(User.GetUserId())
            : new HashSet<int>();

        var dtos = tracks.Select(t => new TrackDto
        {
            Id = t.Id,
            JamendoId = t.JamendoId,
            Title = t.Title,
            Artist = t.Artist,
            Genre = t.Genre,
            AudioUrl = t.AudioUrl,
            CoverUrl = t.CoverUrl,
            Duration = t.Duration,
            IsLiked = likedIds.Contains(t.Id)
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id:int}/stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStream(int id)
    {
        var track = await _trackRepo.GetByIdAsync(id);
        if (track is null)
            return NotFound(new { message = "Трек не найден" });

        return Ok(new { track.Id, track.Title, track.Artist, track.AudioUrl });
    }

    [HttpPost("{id:int}/like")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Like(int id)
    {
        var track = await _trackRepo.GetByIdAsync(id);
        if (track is null)
            return NotFound(new { message = "Трек не найден" });

        var userId = User.GetUserId();
        if (await _interactionRepo.IsLikedAsync(userId, id))
            return Conflict(new { message = "Трек уже в избранном" });

        await _interactionRepo.AddLikeAsync(userId, id);
        return Ok(new { message = "Лайк добавлен" });
    }

    [HttpDelete("{id:int}/like")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unlike(int id)
    {
        var userId = User.GetUserId();
        var removed = await _interactionRepo.RemoveLikeAsync(userId, id);
        if (!removed)
            return NotFound(new { message = "Отметка лайка не найдена" });

        return Ok(new { message = "Лайк снят" });
    }

    [HttpGet("recommendations")]
    [ProducesResponseType(typeof(List<TrackDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Recommendations()
    {
        var items = await _recommendationService.GetRecommendationsAsync(User.GetUserId());
        return Ok(items);
    }
}
