using MusicStream.Api.Data.Interfaces;
using MusicStream.Api.Models;
using Npgsql;

namespace MusicStream.Api.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;

    public UserRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT id, user_name, email, password_hash, role, is_blocked, created_at
            FROM users
            WHERE id = @id;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapUser(reader) : null;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = """
            SELECT id, user_name, email, password_hash, role, is_blocked, created_at
            FROM users
            WHERE LOWER(email) = LOWER(@email);
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapUser(reader) : null;
    }

    public async Task<bool> ExistsByEmailOrUserNameAsync(string email, string userName)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM users
                WHERE LOWER(email) = LOWER(@email) OR LOWER(user_name) = LOWER(@userName)
            );
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("email", email);
        cmd.Parameters.AddWithValue("userName", userName);

        return Convert.ToBoolean(await cmd.ExecuteScalarAsync());
    }

    public async Task<User> CreateAsync(User user)
    {
        const string sql = """
            INSERT INTO users (user_name, email, password_hash, role, is_blocked)
            VALUES (@userName, @email, @passwordHash, @role, @isBlocked)
            RETURNING id, created_at;
            """;

        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("userName", user.UserName);
        cmd.Parameters.AddWithValue("email", user.Email);
        cmd.Parameters.AddWithValue("passwordHash", user.PasswordHash);
        cmd.Parameters.AddWithValue("role", user.Role);
        cmd.Parameters.AddWithValue("isBlocked", user.IsBlocked);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            user.Id = reader.GetInt32(0);
            user.CreatedAt = reader.GetDateTime(1);
        }

        return user;
    }

    public async Task<List<User>> GetAllAsync()
    {
        const string sql = """
            SELECT id, user_name, email, password_hash, role, is_blocked, created_at
            FROM users
            ORDER BY created_at DESC;
            """;

        var list = new List<User>();
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            list.Add(MapUser(reader));
        }

        return list;
    }

    public async Task<bool> SetBlockedAsync(int userId, bool isBlocked)
    {
        const string sql = "UPDATE users SET is_blocked = @isBlocked WHERE id = @id;";
        await using var conn = await _factory.CreateConnectionAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", userId);
        cmd.Parameters.AddWithValue("isBlocked", isBlocked);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static User MapUser(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        UserName = reader.GetString(1),
        Email = reader.GetString(2),
        PasswordHash = reader.GetString(3),
        Role = reader.GetString(4),
        IsBlocked = reader.GetBoolean(5),
        CreatedAt = reader.GetDateTime(6)
    };
}
