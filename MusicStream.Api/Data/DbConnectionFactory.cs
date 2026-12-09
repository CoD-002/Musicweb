using Npgsql;

namespace MusicStream.Api.Data;

public interface IDbConnectionFactory
{
    Task<NpgsqlConnection> CreateConnectionAsync(CancellationToken ct = default);
}

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly NpgsqlDataSource _dataSource;

    public DbConnectionFactory(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public Task<NpgsqlConnection> CreateConnectionAsync(CancellationToken ct = default)
        => _dataSource.OpenConnectionAsync(ct).AsTask();
}
