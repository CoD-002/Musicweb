using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;

namespace MusicStream.Api.Services;

public interface IRecommendationService
{
    Task<List<TrackDto>> GetRecommendationsAsync(int userId);
}

public class RecommendationService : IRecommendationService
{
    private readonly IInteractionRepository _interactionRepo;
    private readonly ITrackRepository _trackRepo;

    public RecommendationService(
        IInteractionRepository interactionRepo,
        ITrackRepository trackRepo)
    {
        _interactionRepo = interactionRepo;
        _trackRepo = trackRepo;
    }

    public async Task<List<TrackDto>> GetRecommendationsAsync(int userId)
    {
        var likedGenres = await _interactionRepo.GetLikedGenresAsync(userId);
        if (likedGenres.Count == 0)
            return new List<TrackDto>();

        var tracks = await _trackRepo.GetRecommendedByGenresAsync(userId, likedGenres, 20);
        return tracks.Select(t => new TrackDto
        {
            Id = t.Id,
            JamendoId = t.JamendoId,
            Title = t.Title,
            Artist = t.Artist,
            Genre = t.Genre,
            AudioUrl = t.AudioUrl,
            CoverUrl = t.CoverUrl,
            Duration = t.Duration,
            IsLiked = false
        }).ToList();
    }
}
