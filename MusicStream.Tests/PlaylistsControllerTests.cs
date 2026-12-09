using Microsoft.AspNetCore.Mvc;
using Moq;
using MusicStream.Api.Controllers;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Models;
using Xunit;

namespace MusicStream.Tests;

public class PlaylistsControllerTests
{
    private readonly Mock<IPlaylistRepository> _playlistRepo = new();
    private readonly Mock<ITrackRepository> _trackRepo = new();

    private PlaylistsController CreateController(int userId = 1)
    {
        var controller = new PlaylistsController(_playlistRepo.Object, _trackRepo.Object);
        TestAuthHelper.SetUser(controller, userId);
        return controller;
    }

    [Fact]
    public async Task Create_ValidPlaylist_ReturnsCreated()
    {
        _playlistRepo.Setup(r => r.ExistsByNameAsync(1, "Мой рок", null)).ReturnsAsync(false);
        _playlistRepo.Setup(r => r.CreateAsync(It.IsAny<Playlist>()))
            .ReturnsAsync((Playlist p) => { p.Id = 10; return p; });

        var controller = CreateController(1);
        var result = await controller.Create(new PlaylistCreateDto { Name = "Мой рок", Description = "Любимые треки" });

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var payload = Assert.IsType<Playlist>(created.Value);
        Assert.Equal(10, payload.Id);
        Assert.Equal("Мой рок", payload.Name);
    }

    [Fact]
    public async Task Create_DuplicateName_ReturnsConflict()
    {
        _playlistRepo.Setup(r => r.ExistsByNameAsync(1, "Мой рок", null)).ReturnsAsync(true);

        var controller = CreateController(1);
        var result = await controller.Create(new PlaylistCreateDto { Name = "Мой рок" });

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task AddTrack_MissingTrack_ReturnsNotFound()
    {
        _playlistRepo.Setup(r => r.GetByIdAndUserAsync(5, 1))
            .ReturnsAsync(new Playlist { Id = 5, Name = "Рок", UserId = 1 });
        _trackRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Track?)null);

        var controller = CreateController(1);
        var result = await controller.AddTrack(5, new AddTrackDto { TrackId = 999 });

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task AddTrack_DuplicateTrack_ReturnsConflict()
    {
        _playlistRepo.Setup(r => r.GetByIdAndUserAsync(5, 1))
            .ReturnsAsync(new Playlist { Id = 5, Name = "Рок", UserId = 1 });
        _trackRepo.Setup(r => r.GetByIdAsync(2))
            .ReturnsAsync(new Track { Id = 2, JamendoId = "t2", Title = "Sunset Drive" });
        _playlistRepo.Setup(r => r.ContainsTrackAsync(5, 2)).ReturnsAsync(true);

        var controller = CreateController(1);
        var result = await controller.AddTrack(5, new AddTrackDto { TrackId = 2 });

        Assert.IsType<ConflictObjectResult>(result);
    }
}
