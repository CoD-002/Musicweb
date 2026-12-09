using System.Net;
using System.Text;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.Exceptions;
using MusicStream.Api.Models;
using MusicStream.Api.Services;
using Xunit;

namespace MusicStream.Tests;

public class JamendoServiceTests
{
    private static IConfiguration BuildConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jamendo:ClientId"] = "test-client-id"
            })
            .Build();

    [Fact]
    public async Task SearchAsync_WhenApiFails_ThrowsExternalApiException()
    {
        var mockHttp = new Mock<HttpMessageHandler>();
        mockHttp.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("Timeout"));

        var client = new HttpClient(mockHttp.Object)
        {
            BaseAddress = new Uri("https://api.jamendo.com/v3.0/")
        };

        var service = new JamendoService(
            client,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
            Mock.Of<ITrackRepository>(),
            Mock.Of<ILogger<JamendoService>>(),
            BuildConfig());

        await Assert.ThrowsAsync<ExternalApiException>(() => service.SearchAsync("rock"));
    }

    [Fact]
    public async Task SearchAsync_IdenticalSecondQuery_ReturnsCachedTracks()
    {
        const string json = """
            {
              "results": [
                {
                  "id": "101",
                  "name": "Neon Pulse",
                  "artist_name": "Synthwave Lab",
                  "genre": "Electronic",
                  "audio": "https://cdn.jamendo.com/101.mp3",
                  "image": "https://cdn.jamendo.com/101.jpg",
                  "duration": 210
                }
              ]
            }
            """;

        var mockHttp = new Mock<HttpMessageHandler>();
        mockHttp.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });

        var trackRepo = new Mock<ITrackRepository>();
        trackRepo.Setup(r => r.UpsertRangeAsync(It.IsAny<IEnumerable<Track>>()))
            .ReturnsAsync((IEnumerable<Track> items) =>
            {
                var list = items.ToList();
                list[0].Id = 1;
                return list;
            });

        var client = new HttpClient(mockHttp.Object)
        {
            BaseAddress = new Uri("https://api.jamendo.com/v3.0/")
        };

        var service = new JamendoService(
            client,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
            trackRepo.Object,
            Mock.Of<ILogger<JamendoService>>(),
            BuildConfig());

        var first = await service.SearchAsync("neon", "electronic");
        var second = await service.SearchAsync("neon", "electronic");

        Assert.Single(first);
        Assert.Single(second);
        mockHttp.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task SearchAsync_WhenHeadersStatusFailed_ThrowsExternalApiException()
    {
        const string json = """
            {
              "headers": {
                "status": "failed",
                "code": 5,
                "error_message": "Jamendo Api Invalid Client Id Error"
              },
              "results": []
            }
            """;

        var mockHttp = new Mock<HttpMessageHandler>();
        mockHttp.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });

        var client = new HttpClient(mockHttp.Object)
        {
            BaseAddress = new Uri("https://api.jamendo.com/v3.0/")
        };

        var service = new JamendoService(
            client,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
            Mock.Of<ITrackRepository>(),
            Mock.Of<ILogger<JamendoService>>(),
            BuildConfig());

        await Assert.ThrowsAsync<ExternalApiException>(() => service.SearchAsync("rock"));
    }

    [Fact]
    public async Task SearchAsync_WhenPlaceholderClientId_ThrowsExternalApiException()
    {
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jamendo:ClientId"] = "YOUR_JAMENDO_CLIENT_ID"
            })
            .Build();

        var client = new HttpClient(new Mock<HttpMessageHandler>().Object)
        {
            BaseAddress = new Uri("https://api.jamendo.com/v3.0/")
        };

        var service = new JamendoService(
            client,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
            Mock.Of<ITrackRepository>(),
            Mock.Of<ILogger<JamendoService>>(),
            cfg);

        await Assert.ThrowsAsync<ExternalApiException>(() => service.SearchAsync("rock"));
    }

    [Fact]
    public async Task SearchAsync_WhenGenresIsSpaceSeparatedString_ParsesCorrectly()
    {
        const string json = """
            {
              "headers": {
                "status": "success",
                "code": 0
              },
              "results": [
                {
                  "id": "2337629",
                  "name": "LiveMusics Texas Country Rock",
                  "artist_name": "LiveMusics",
                  "audio": "https://prod-1.storage.jamendo.com/?trackid=2337629&format=mp32",
                  "image": "https://usercontent.jamendo.com?type=album&id=643580",
                  "duration": 156,
                  "musicinfo": {
                    "tags": {
                      "genres": "countryrock rock bluesrock",
                      "vartags": "energetic sport"
                    }
                  }
                }
              ]
            }
            """;

        var mockHttp = new Mock<HttpMessageHandler>();
        mockHttp.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });

        var trackRepo = new Mock<ITrackRepository>();
        trackRepo.Setup(r => r.UpsertRangeAsync(It.IsAny<IEnumerable<Track>>()))
            .ReturnsAsync((IEnumerable<Track> items) =>
            {
                var list = items.ToList();
                list[0].Id = 1;
                return list;
            });

        var client = new HttpClient(mockHttp.Object)
        {
            BaseAddress = new Uri("https://api.jamendo.com/v3.0/")
        };

        var service = new JamendoService(
            client,
            new MemoryCache(new MemoryCacheOptions { SizeLimit = 100 }),
            trackRepo.Object,
            Mock.Of<ILogger<JamendoService>>(),
            BuildConfig());

        var tracks = await service.SearchAsync("rock", "rock");

        Assert.Single(tracks);
        Assert.Equal("rock", tracks[0].Genre);
    }
}
