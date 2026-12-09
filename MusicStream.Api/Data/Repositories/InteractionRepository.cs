using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using Npgsql;

namespace MusicStream.Api.Data.Repositories;

public class InteractionRepository : IInteractionRepository
{
    private readonly IDbConnectionFactory _factory;

    public InteractionRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<bool> IsLikedAsync(int userId, int trackId)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM likes WHERE user_id = @userId AND track_id = @trackId);";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("trackId", trackId);

        return Convert.ToBoolean(await cmd.ExecuteScalarAsync());
    }

    public async Task<HashSet<int>> GetLikedTrackIdsAsync(int userId)
    {
        const string sql = "SELECT track_id FROM likes WHERE user_id = @userId;";
        var set = new HashSet<int>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            set.Add(reader.GetInt32(0));
        }

        return set;
    }

    public async Task<List<string>> GetLikedGenresAsync(int userId)
    {
        const string sql = """
            SELECT DISTINCT t.genre
            FROM likes l
            INNER JOIN tracks t ON t.id = l.track_id
            WHERE l.user_id = @userId;
            """;

        var genres = new List<string>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            genres.Add(reader.GetString(0));
        }

        return genres;
    }

    public async Task<bool> AddLikeAsync(int userId, int trackId)
    {
        const string sql = """
            INSERT INTO likes (user_id, track_id)
            VALUES (@userId, @trackId)
            ON CONFLICT (user_id, track_id) DO NOTHING;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("trackId", trackId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> RemoveLikeAsync(int userId, int trackId)
    {
        const string sql = "DELETE FROM likes WHERE user_id = @userId AND track_id = @trackId;";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("trackId", trackId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task RecordHistoryAsync(int userId, int trackId, bool isFullPlay)
    {
        const string findSql = """
            SELECT id FROM listen_history
            WHERE user_id = @userId
              AND track_id = @trackId
              AND listened_at > NOW() - INTERVAL '5 minutes'
            ORDER BY listened_at DESC
            LIMIT 1;
            """;

        const string updateSql = "UPDATE listen_history SET is_full_play = is_full_play OR @isFullPlay, listened_at = NOW() WHERE id = @id;";
        const string insertSql = """
            INSERT INTO listen_history (user_id, track_id, is_full_play)
            VALUES (@userId, @trackId, @isFullPlay);
            """;

        await using var conn = await _factory.CreateConnectionAsync();

        object? existingId;
        await using (var findCmd = new NpgsqlCommand(findSql, conn))
        {
            findCmd.Parameters.AddWithValue("userId", userId);
            findCmd.Parameters.AddWithValue("trackId", trackId);
            existingId = await findCmd.ExecuteScalarAsync();
        }

        if (existingId is not null && existingId is not DBNull)
        {
            var id = Convert.ToInt32(existingId);
            await using var updateCmd = new NpgsqlCommand(updateSql, conn);
            updateCmd.Parameters.AddWithValue("id", id);
            updateCmd.Parameters.AddWithValue("isFullPlay", isFullPlay);
            await updateCmd.ExecuteNonQueryAsync();
        }
        else
        {
            await using var insertCmd = new NpgsqlCommand(insertSql, conn);
            insertCmd.Parameters.AddWithValue("userId", userId);
            insertCmd.Parameters.AddWithValue("trackId", trackId);
            insertCmd.Parameters.AddWithValue("isFullPlay", isFullPlay);
            await insertCmd.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<ListenHistoryDto>> GetHistoryAsync(int userId, int limit = 50)
    {
        const string sql = """
            SELECT h.id, h.listened_at, h.is_full_play,
                   t.id, t.jamendo_id, t.title, t.artist, t.genre, t.audio_url, t.cover_url, t.duration,
                   EXISTS(SELECT 1 FROM likes l WHERE l.track_id = t.id AND l.user_id = @userId) AS is_liked
            FROM listen_history h
            INNER JOIN tracks t ON t.id = h.track_id
            WHERE h.user_id = @userId
            ORDER BY h.listened_at DESC
            LIMIT @limit;
            """;

        var list = new List<ListenHistoryDto>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("limit", limit);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new ListenHistoryDto
            {
                Id = reader.GetInt32(0),
                ListenedAt = reader.GetDateTime(1),
                IsFullPlay = reader.GetBoolean(2),
                Track = new TrackDto
                {
                    Id = reader.GetInt32(3),
                    JamendoId = reader.GetString(4),
                    Title = reader.GetString(5),
                    Artist = reader.GetString(6),
                    Genre = reader.GetString(7),
                    AudioUrl = reader.GetString(8),
                    CoverUrl = reader.GetString(9),
                    Duration = reader.GetInt32(10),
                    IsLiked = reader.GetBoolean(11)
                }
            });
        }

        return list;
    }

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM users) AS users_count,
                (SELECT COUNT(*) FROM tracks) AS tracks_count,
                (SELECT COUNT(*) FROM playlists) AS playlists_count,
                (SELECT COUNT(*) FROM likes) AS likes_count,
                (SELECT COUNT(*) FROM listen_history) AS listens_count,
                (SELECT COUNT(*) FROM listen_history WHERE is_full_play = TRUE) AS full_plays_count;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) return new AdminStatsDto();

        return new AdminStatsDto
        {
            Users = Convert.ToInt32(reader.GetInt64(0)),
            TracksCached = Convert.ToInt32(reader.GetInt64(1)),
            Playlists = Convert.ToInt32(reader.GetInt64(2)),
            Likes = Convert.ToInt32(reader.GetInt64(3)),
            Listens = Convert.ToInt32(reader.GetInt64(4)),
            FullPlays = Convert.ToInt32(reader.GetInt64(5))
        };
    }
}
