using MusicStream.Api.DTOs;

namespace MusicStream.Api.Data.Interfaces;

public interface IInteractionRepository
{
    Task<bool> IsLikedAsync(int userId, int trackId);
    Task<HashSet<int>> GetLikedTrackIdsAsync(int userId);
    Task<List<string>> GetLikedGenresAsync(int userId);
    Task<bool> AddLikeAsync(int userId, int trackId);
    Task<bool> RemoveLikeAsync(int userId, int trackId);
    Task RecordHistoryAsync(int userId, int trackId, bool isFullPlay);
    Task<List<ListenHistoryDto>> GetHistoryAsync(int userId, int limit = 50);
    Task<AdminStatsDto> GetStatsAsync();
}
