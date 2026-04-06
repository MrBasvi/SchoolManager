using Microsoft.Data.Sqlite;
using System.Data.Common;

namespace SchoolManager.Infrastructure.Data;

/// <summary>
/// Создает открытые SQLite-соединения и применяет необходимые PRAGMA-настройки.
/// </summary>
public class SqliteConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    /// <summary>
    /// Инициализирует фабрику SQLite-подключений.
    /// </summary>
    /// <param name="connectionString">Строка подключения к SQLite.</param>
    public SqliteConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var pragmaCommand = connection.CreateCommand();
        pragmaCommand.CommandText = "PRAGMA foreign_keys = ON;";
        await pragmaCommand.ExecuteNonQueryAsync(ct);

        return connection;
    }
}

