using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using MusicStream.Api.Controllers;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.Models;
using MusicStream.Api.Services;
using Xunit;

namespace MusicStream.Tests;

public class TracksControllerTests
{
    private readonly Mock<IJamendoService> _jamendo = new();
    private readonly Mock<ITrackRepository> _trackRepo = new();
    private readonly Mock<IInteractionRepository> _interactionRepo = new();
    private readonly Mock<IRecommendationService> _recService = new();

    private TracksController CreateController(int userId = 1)
    {
        var controller = new TracksController(
            _jamendo.Object,
            _trackRepo.Object,
            _interactionRepo.Object,
            _recService.Object,
            Mock.Of<ILogger<TracksController>>());
        TestAuthHelper.SetUser(controller, userId);
        return controller;
    }

    [Fact]
    public async Task Like_SecondTime_ReturnsConflict()
    {
        _trackRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Track { Id = 1, JamendoId = "t1", Title = "Electric Horizon", Genre = "Rock" });
        _interactionRepo.Setup(r => r.IsLikedAsync(1, 1)).ReturnsAsync(true);

        var controller = CreateController(1);
        var result = await controller.Like(1);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task GetStream_MissingTrack_ReturnsNotFound()
    {
        _trackRepo.Setup(r => r.GetByIdAsync(404)).ReturnsAsync((Track?)null);

        var controller = CreateController(1);
        var result = await controller.GetStream(404);

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
