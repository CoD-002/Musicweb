using MusicStream.Api.DTOs;
using MusicStream.Api.Models;

namespace MusicStream.Api.Data.Interfaces;

public interface IPlaylistRepository
{
    Task<List<PlaylistDto>> GetByUserAsync(int userId);
    Task<PlaylistDetailDto?> GetDetailAsync(int playlistId, int userId);
    Task<Playlist?> GetByIdAndUserAsync(int playlistId, int userId);
    Task<bool> ExistsByNameAsync(int userId, string name, int? excludePlaylistId = null);
    Task<Playlist> CreateAsync(Playlist playlist);
    Task<bool> UpdateAsync(int playlistId, int userId, string name, string? description);
    Task<bool> DeleteAsync(int playlistId, int userId);
    Task<bool> ContainsTrackAsync(int playlistId, int trackId);
    Task AddTrackAsync(int playlistId, int trackId);
    Task<bool> RemoveTrackAsync(int playlistId, int trackId);
}
