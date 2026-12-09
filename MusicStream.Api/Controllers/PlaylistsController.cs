using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Extensions;
using MusicStream.Api.Models;

namespace MusicStream.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/playlists")]
public class PlaylistsController : ControllerBase
{
    private readonly IPlaylistRepository _playlistRepo;
    private readonly ITrackRepository _trackRepo;

    public PlaylistsController(
        IPlaylistRepository playlistRepo,
        ITrackRepository trackRepo)
    {
        _playlistRepo = playlistRepo;
        _trackRepo = trackRepo;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PlaylistDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMine()
    {
        var list = await _playlistRepo.GetByUserAsync(User.GetUserId());
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PlaylistDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var detail = await _playlistRepo.GetDetailAsync(id, User.GetUserId());
        if (detail is null)
            return NotFound(new { message = "Плейлист не найден" });

        return Ok(detail);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Playlist), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] PlaylistCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.GetUserId();
        var name = dto.Name.Trim();

        if (await _playlistRepo.ExistsByNameAsync(userId, name))
            return Conflict(new { message = "Плейлист с таким названием уже существует" });

        var created = await _playlistRepo.CreateAsync(new Playlist
        {
            Name = name,
            Description = dto.Description?.Trim(),
            UserId = userId
        });

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Rename(int id, [FromBody] PlaylistCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.GetUserId();
        var existing = await _playlistRepo.GetByIdAndUserAsync(id, userId);
        if (existing is null)
            return NotFound(new { message = "Плейлист не найден" });

        var name = dto.Name.Trim();
        if (await _playlistRepo.ExistsByNameAsync(userId, name, id))
            return Conflict(new { message = "Плейлист с таким названием уже существует" });

        await _playlistRepo.UpdateAsync(id, userId, name, dto.Description?.Trim());
        return Ok(new { message = "Плейлист обновлён" });
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _playlistRepo.DeleteAsync(id, User.GetUserId());
        if (!deleted)
            return NotFound(new { message = "Плейлист не найден" });

        return Ok(new { message = "Плейлист удалён" });
    }

    [HttpPost("{id:int}/tracks")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddTrack(int id, [FromBody] AddTrackDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.GetUserId();
        var playlist = await _playlistRepo.GetByIdAndUserAsync(id, userId);
        if (playlist is null)
            return NotFound(new { message = "Плейлист не найден" });

        var track = await _trackRepo.GetByIdAsync(dto.TrackId);
        if (track is null)
            return NotFound(new { message = "Трек не найден" });

        if (await _playlistRepo.ContainsTrackAsync(id, dto.TrackId))
            return Conflict(new { message = "Трек уже добавлен в плейлист" });

        await _playlistRepo.AddTrackAsync(id, dto.TrackId);
        return Ok(new { message = "Трек добавлен в плейлист" });
    }

    [HttpDelete("{id:int}/tracks/{trackId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveTrack(int id, int trackId)
    {
        var playlist = await _playlistRepo.GetByIdAndUserAsync(id, User.GetUserId());
        if (playlist is null)
            return NotFound(new { message = "Плейлист не найден" });

        var removed = await _playlistRepo.RemoveTrackAsync(id, trackId);
        if (!removed)
            return NotFound(new { message = "Трек не найден в плейлисте" });

        return Ok(new { message = "Трек удалён из плейлиста" });
    }
}
