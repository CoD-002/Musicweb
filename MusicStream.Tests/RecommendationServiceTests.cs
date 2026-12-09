using Moq;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.Models;
using MusicStream.Api.Services;
using Xunit;

namespace MusicStream.Tests;

public class RecommendationServiceTests
{
    [Fact]
    public async Task GetRecommendations_ExcludesLikedAndMatchesGenres()
    {
        var interactionRepo = new Mock<IInteractionRepository>();
        var trackRepo = new Mock<ITrackRepository>();

        interactionRepo.Setup(r => r.GetLikedGenresAsync(1))
            .ReturnsAsync(new List<string> { "Rock" });

        trackRepo.Setup(r => r.GetRecommendedByGenresAsync(1, It.Is<IReadOnlyList<string>>(g => g.Contains("Rock")), 20))
            .ReturnsAsync(new List<Track>
            {
                new() { Id = 2, JamendoId = "t2", Title = "Midnight Riff", Artist = "Band B", Genre = "Rock" }
            });

        var service = new RecommendationService(interactionRepo.Object, trackRepo.Object);
        var result = await service.GetRecommendationsAsync(1);

        Assert.Single(result);
        Assert.Equal("Midnight Riff", result[0].Title);
        Assert.False(result[0].IsLiked);
    }

    [Fact]
    public async Task GetRecommendations_WhenNoLikes_ReturnsEmptyList()
    {
        var interactionRepo = new Mock<IInteractionRepository>();
        var trackRepo = new Mock<ITrackRepository>();

        interactionRepo.Setup(r => r.GetLikedGenresAsync(1))
            .ReturnsAsync(new List<string>());

        var service = new RecommendationService(interactionRepo.Object, trackRepo.Object);
        var result = await service.GetRecommendationsAsync(1);

        Assert.Empty(result);
        trackRepo.Verify(r => r.GetRecommendedByGenresAsync(It.IsAny<int>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<int>()), Times.Never);
    }
}
