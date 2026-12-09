using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.Models;
using Npgsql;

namespace MusicStream.Api.Data.Repositories;

public class TrackRepository : ITrackRepository
{
    private readonly IDbConnectionFactory _factory;

    public TrackRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<Track>> UpsertRangeAsync(IEnumerable<Track> tracks)
    {
        var saved = new List<Track>();
        const string sql = """
            INSERT INTO tracks (jamendo_id, title, artist, genre, audio_url, cover_url, duration)
            VALUES (@jamendoId, @title, @artist, @genre, @audioUrl, @coverUrl, @duration)
            ON CONFLICT (jamendo_id) DO UPDATE SET
                title = EXCLUDED.title,
                artist = EXCLUDED.artist,
                genre = EXCLUDED.genre,
                audio_url = EXCLUDED.audio_url,
                cover_url = EXCLUDED.cover_url,
                duration = EXCLUDED.duration
            RETURNING id;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        foreach (var track in tracks)
        {
            await using var cmd = new NpgsqlCommand(sql, conn, tx);
            cmd.Parameters.AddWithValue("jamendoId", track.JamendoId);
            cmd.Parameters.AddWithValue("title", track.Title);
            cmd.Parameters.AddWithValue("artist", track.Artist);
            cmd.Parameters.AddWithValue("genre", track.Genre);
            cmd.Parameters.AddWithValue("audioUrl", track.AudioUrl);
            cmd.Parameters.AddWithValue("coverUrl", track.CoverUrl);
            cmd.Parameters.AddWithValue("duration", track.Duration);

            var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            track.Id = id;
            saved.Add(track);
        }

        await tx.CommitAsync();
        return saved;
    }

    public async Task<Track?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT id, jamendo_id, title, artist, genre, audio_url, cover_url, duration
            FROM tracks
            WHERE id = @id;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapTrack(reader) : null;
    }

    public async Task<List<Track>> GetRecommendedByGenresAsync(int userId, IReadOnlyList<string> genres, int limit = 20)
    {
        if (genres.Count == 0) return new List<Track>();

        const string sql = """
            SELECT t.id, t.jamendo_id, t.title, t.artist, t.genre, t.audio_url, t.cover_url, t.duration
            FROM tracks t
            LEFT JOIN likes l_all ON l_all.track_id = t.id
            WHERE LOWER(t.genre) = ANY(@genres)
              AND NOT EXISTS (
                  SELECT 1 FROM likes l_user
                  WHERE l_user.track_id = t.id AND l_user.user_id = @userId
              )
            GROUP BY t.id
            ORDER BY COUNT(l_all.id) DESC, t.id DESC
            LIMIT @limit;
            """;

        var normalizedGenres = genres
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .Select(g => g.Trim().ToLowerInvariant())
            .Distinct()
            .ToArray();
        if (normalizedGenres.Length == 0) return new List<Track>();

        var result = new List<Track>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("genres", normalizedGenres);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("limit", limit);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(MapTrack(reader));
        }

        return result;
    }

    public async Task<int> CountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM tracks;";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    private static Track MapTrack(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        JamendoId = reader.GetString(1),
        Title = reader.GetString(2),
        Artist = reader.GetString(3),
        Genre = reader.GetString(4),
        AudioUrl = reader.GetString(5),
        CoverUrl = reader.GetString(6),
        Duration = reader.GetInt32(7)
    };
}
