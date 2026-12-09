using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Exceptions;
using MusicStream.Api.Models;

namespace MusicStream.Api.Services;

public interface IJamendoService
{
    Task<List<Track>> SearchAsync(string query, string? genre = null, string? artist = null);
    (int ExternalRequests, int CacheHits) GetApiMetrics();
}

public class JamendoService : IJamendoService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ITrackRepository _trackRepo;
    private readonly ILogger<JamendoService> _logger;
    private readonly string _clientId;

    private static int _externalRequests;
    private static int _cacheHits;

    public JamendoService(
        HttpClient http,
        IMemoryCache cache,
        ITrackRepository trackRepo,
        ILogger<JamendoService> logger,
        IConfiguration cfg)
    {
        _http = http;
        _cache = cache;
        _trackRepo = trackRepo;
        _logger = logger;
        _clientId = cfg["Jamendo:ClientId"] ?? string.Empty;
    }

    public async Task<List<Track>> SearchAsync(string query, string? genre = null, string? artist = null)
    {
        var normalizedQuery = query.Trim().ToLowerInvariant();
        var normalizedGenre = genre?.Trim().ToLowerInvariant() ?? string.Empty;
        var normalizedArtist = artist?.Trim().ToLowerInvariant() ?? string.Empty;
        var cacheKey = $"jamendo:{normalizedQuery}:{normalizedGenre}:{normalizedArtist}";

        if (_cache.TryGetValue(cacheKey, out List<Track>? cached) && cached is not null)
        {
            Interlocked.Increment(ref _cacheHits);
            return cached;
        }

        if (string.IsNullOrWhiteSpace(_clientId) ||
            _clientId.Equals("YOUR_JAMENDO_CLIENT_ID", StringComparison.OrdinalIgnoreCase))
        {
            throw new ExternalApiException("Не настроен ключ Jamendo:ClientId в конфигурации сервера");
        }

        try
        {
            var url = $"tracks/?client_id={Uri.EscapeDataString(_clientId)}&format=json&limit=30" +
                      "&include=musicinfo&audioformat=mp32";

            if (!string.IsNullOrWhiteSpace(query))
                url += $"&namesearch={Uri.EscapeDataString(query.Trim())}";

            if (!string.IsNullOrWhiteSpace(genre))
                url += $"&tags={Uri.EscapeDataString(genre.Trim())}";

            if (!string.IsNullOrWhiteSpace(artist))
                url += $"&artist_name={Uri.EscapeDataString(artist.Trim())}";

            Interlocked.Increment(ref _externalRequests);
            var response = await _http.GetFromJsonAsync<JamendoResponse>(url);

            if (response?.Headers is not null &&
                !string.Equals(response.Headers.Status, "success", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogError(
                    "Jamendo API вернул ошибку {Code}: {Message}",
                    response.Headers.Code,
                    response.Headers.ErrorMessage);
                throw new ExternalApiException(
                    $"Ошибка Jamendo API (код {response.Headers.Code}): {response.Headers.ErrorMessage}");
            }

            var mapped = response?.Results
                .Select(dto => MapToTrack(dto, genre))
                .Where(t => !string.IsNullOrWhiteSpace(t.JamendoId) && !string.IsNullOrWhiteSpace(t.Title))
                .ToList() ?? new List<Track>();

            var saved = mapped.Count > 0
                ? await _trackRepo.UpsertRangeAsync(mapped)
                : mapped;

            _cache.Set(cacheKey, saved, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                Size = 1
            });

            return saved;
        }
        catch (ExternalApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка обращения к Jamendo API по запросу {Query}", query);
            throw new ExternalApiException("Внешний каталог временно недоступен");
        }
    }

    public (int ExternalRequests, int CacheHits) GetApiMetrics()
        => (Volatile.Read(ref _externalRequests), Volatile.Read(ref _cacheHits));

    private static Track MapToTrack(JamendoTrackDto dto, string? requestedGenre = null)
    {
        var genres = dto.MusicInfo?.Tags?.Genres;
        var matchedRequested = !string.IsNullOrWhiteSpace(requestedGenre) && genres is not null
            ? genres.FirstOrDefault(g => g.Equals(requestedGenre.Trim(), StringComparison.OrdinalIgnoreCase))
            : null;

        var genre = matchedRequested
                    ?? genres?.FirstOrDefault(g => !string.IsNullOrWhiteSpace(g))
                    ?? dto.MusicInfo?.Tags?.VarTags?.FirstOrDefault(g => !string.IsNullOrWhiteSpace(g))
                    ?? (!string.IsNullOrWhiteSpace(dto.Genre) ? dto.Genre : null)
                    ?? (!string.IsNullOrWhiteSpace(requestedGenre) ? requestedGenre.Trim() : null)
                    ?? "Unknown";

        var coverUrl = !string.IsNullOrWhiteSpace(dto.Image)
            ? dto.Image
            : dto.AlbumImage ?? string.Empty;

        return new Track
        {
            JamendoId = dto.Id,
            Title = dto.Name,
            Artist = dto.ArtistName,
            Genre = genre,
            AudioUrl = dto.Audio,
            CoverUrl = coverUrl,
            Duration = dto.Duration
        };
    }
}
