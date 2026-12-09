using Npgsql;

namespace MusicStream.Api.Data;

public class DbInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<DbInitializer> _logger;

    public DbInitializer(
        IDbConnectionFactory connectionFactory,
        IConfiguration config,
        ILogger<DbInitializer> logger)
    {
        _connectionFactory = connectionFactory;
        _config = config;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        var schemaPath = Path.Combine(AppContext.BaseDirectory, "Data", "schema.sql");
        if (!File.Exists(schemaPath))
        {
            _logger.LogWarning("Файл схемы базы данных не найден: {Path}", schemaPath);
            return;
        }

        var sql = await File.ReadAllTextAsync(schemaPath, ct);

        await using var conn = await _connectionFactory.CreateConnectionAsync(ct);
        await using (var cmd = new NpgsqlCommand(sql, conn))
        {
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await SeedDefaultAdminAsync(conn, ct);
        _logger.LogInformation("Схема PostgreSQL инициализирована");
    }

    private async Task SeedDefaultAdminAsync(NpgsqlConnection conn, CancellationToken ct)
    {
        const string checkSql = "SELECT COUNT(*) FROM users WHERE role = 'Admin'";
        await using var checkCmd = new NpgsqlCommand(checkSql, conn);
        var count = Convert.ToInt64(await checkCmd.ExecuteScalarAsync(ct));
        if (count > 0) return;

        var adminEmail = _config["SeedAdmin:Email"] ?? "admin@musicstream.local";
        var adminUser = _config["SeedAdmin:UserName"] ?? "admin";
        var adminPassword = _config["SeedAdmin:Password"] ?? "Admin123!";
        var hash = BCrypt.Net.BCrypt.HashPassword(adminPassword);

        const string insertSql = """
            INSERT INTO users (user_name, email, password_hash, role, is_blocked)
            VALUES (@userName, @email, @passwordHash, 'Admin', FALSE)
            ON CONFLICT (email) DO NOTHING;
            """;

        await using var insertCmd = new NpgsqlCommand(insertSql, conn);
        insertCmd.Parameters.AddWithValue("userName", adminUser);
        insertCmd.Parameters.AddWithValue("email", adminEmail);
        insertCmd.Parameters.AddWithValue("passwordHash", hash);
        await insertCmd.ExecuteNonQueryAsync(ct);
    }
}
