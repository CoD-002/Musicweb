using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.DTOs;
using MusicStream.Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace MusicStream.Api.Data.Repositories;

public class PlaylistRepository : IPlaylistRepository
{
    private readonly IDbConnectionFactory _factory;

    public PlaylistRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<List<PlaylistDto>> GetByUserAsync(int userId)
    {
        const string sql = """
            SELECT p.id, p.name, p.description, p.created_at, COUNT(pt.track_id) AS track_count
            FROM playlists p
            LEFT JOIN playlist_tracks pt ON pt.playlist_id = p.id
            WHERE p.user_id = @userId
            GROUP BY p.id
            ORDER BY p.created_at DESC;
            """;

        var result = new List<PlaylistDto>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new PlaylistDto
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                CreatedAt = reader.GetDateTime(3),
                TrackCount = Convert.ToInt32(reader.GetInt64(4))
            });
        }

        return result;
    }

    public async Task<PlaylistDetailDto?> GetDetailAsync(int playlistId, int userId)
    {
        const string playlistSql = """
            SELECT id, name, description, created_at
            FROM playlists
            WHERE id = @playlistId AND user_id = @userId;
            """;

        const string tracksSql = """
            SELECT t.id, t.jamendo_id, t.title, t.artist, t.genre, t.audio_url, t.cover_url, t.duration,
                   EXISTS(SELECT 1 FROM likes l WHERE l.track_id = t.id AND l.user_id = @userId) AS is_liked
            FROM playlist_tracks pt
            INNER JOIN tracks t ON t.id = pt.track_id
            WHERE pt.playlist_id = @playlistId
            ORDER BY pt.position ASC;
            """;

        await using var conn = await _factory.CreateConnectionAsync();

        PlaylistDetailDto? detail = null;
        await using (var cmd = new NpgsqlCommand(playlistSql, conn))
        {
            cmd.Parameters.AddWithValue("playlistId", playlistId);
            cmd.Parameters.AddWithValue("userId", userId);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                detail = new PlaylistDetailDto
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                    CreatedAt = reader.GetDateTime(3)
                };
            }
        }

        if (detail is null) return null;

        await using (var cmd = new NpgsqlCommand(tracksSql, conn))
        {
            cmd.Parameters.AddWithValue("playlistId", playlistId);
            cmd.Parameters.AddWithValue("userId", userId);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                detail.Tracks.Add(new TrackDto
                {
                    Id = reader.GetInt32(0),
                    JamendoId = reader.GetString(1),
                    Title = reader.GetString(2),
                    Artist = reader.GetString(3),
                    Genre = reader.GetString(4),
                    AudioUrl = reader.GetString(5),
                    CoverUrl = reader.GetString(6),
                    Duration = reader.GetInt32(7),
                    IsLiked = reader.GetBoolean(8)
                });
            }
        }

        return detail;
    }

    public async Task<Playlist?> GetByIdAndUserAsync(int playlistId, int userId)
    {
        const string sql = """
            SELECT id, name, description, user_id, created_at
            FROM playlists
            WHERE id = @playlistId AND user_id = @userId;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("playlistId", playlistId);
        cmd.Parameters.AddWithValue("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new Playlist
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            UserId = reader.GetInt32(3),
            CreatedAt = reader.GetDateTime(4)
        };
    }

    public async Task<bool> ExistsByNameAsync(int userId, string name, int? excludePlaylistId = null)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM playlists
                WHERE user_id = @userId
                  AND LOWER(name) = LOWER(@name)
                  AND (@excludeId IS NULL OR id <> @excludeId)
            );
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.Add(new NpgsqlParameter("excludeId", NpgsqlDbType.Integer)
        {
            Value = (object?)excludePlaylistId ?? DBNull.Value
        });

        return Convert.ToBoolean(await cmd.ExecuteScalarAsync());
    }

    public async Task<Playlist> CreateAsync(Playlist playlist)
    {
        const string sql = """
            INSERT INTO playlists (name, description, user_id)
            VALUES (@name, @description, @userId)
            RETURNING id, created_at;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("name", playlist.Name);
        cmd.Parameters.AddWithValue("description", (object?)playlist.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("userId", playlist.UserId);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            playlist.Id = reader.GetInt32(0);
            playlist.CreatedAt = reader.GetDateTime(1);
        }

        return playlist;
    }

    public async Task<bool> UpdateAsync(int playlistId, int userId, string name, string? description)
    {
        const string sql = """
            UPDATE playlists
            SET name = @name, description = @description
            WHERE id = @playlistId AND user_id = @userId;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("playlistId", playlistId);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("description", (object?)description ?? DBNull.Value);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int playlistId, int userId)
    {
        const string sql = "DELETE FROM playlists WHERE id = @playlistId AND user_id = @userId;";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("playlistId", playlistId);
        cmd.Parameters.AddWithValue("userId", userId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> ContainsTrackAsync(int playlistId, int trackId)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM playlist_tracks
                WHERE playlist_id = @playlistId AND track_id = @trackId
            );
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("playlistId", playlistId);
        cmd.Parameters.AddWithValue("trackId", trackId);

        return Convert.ToBoolean(await cmd.ExecuteScalarAsync());
    }

    public async Task AddTrackAsync(int playlistId, int trackId)
    {
        const string posSql = "SELECT COALESCE(MAX(position), 0) + 1 FROM playlist_tracks WHERE playlist_id = @playlistId;";
        const string insertSql = """
            INSERT INTO playlist_tracks (playlist_id, track_id, position)
            VALUES (@playlistId, @trackId, @position);
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        int nextPos;
        await using (var posCmd = new NpgsqlCommand(posSql, conn, tx))
        {
            posCmd.Parameters.AddWithValue("playlistId", playlistId);
            nextPos = Convert.ToInt32(await posCmd.ExecuteScalarAsync());
        }

        await using (var insertCmd = new NpgsqlCommand(insertSql, conn, tx))
        {
            insertCmd.Parameters.AddWithValue("playlistId", playlistId);
            insertCmd.Parameters.AddWithValue("trackId", trackId);
            insertCmd.Parameters.AddWithValue("position", nextPos);
            await insertCmd.ExecuteNonQueryAsync();
        }

        await tx.CommitAsync();
    }

    public async Task<bool> RemoveTrackAsync(int playlistId, int trackId)
    {
        const string sql = "DELETE FROM playlist_tracks WHERE playlist_id = @playlistId AND track_id = @trackId;";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("playlistId", playlistId);
        cmd.Parameters.AddWithValue("trackId", trackId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
