using MusicStream.Api.Models;

namespace MusicStream.Api.Data.Interfaces;

public interface ITrackRepository
{
    Task<List<Track>> UpsertRangeAsync(IEnumerable<Track> tracks);
    Task<Track?> GetByIdAsync(int id);
    Task<List<Track>> GetRecommendedByGenresAsync(int userId, IReadOnlyList<string> genres, int limit = 20);
    Task<int> CountAsync();
}
