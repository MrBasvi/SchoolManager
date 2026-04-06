using Microsoft.Extensions.Hosting;

namespace SchoolManager.Infrastructure.Data;

/// <summary>
/// Применяет SQL-схему базы данных при запуске приложения.
/// </summary>
public class DatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IHostEnvironment _environment;

    /// <summary>
    /// Инициализирует компонент подготовки базы данных.
    /// </summary>
    /// <param name="connectionFactory">Фабрика подключений к базе данных.</param>
    /// <param name="environment">Информация о среде и корневом каталоге приложения.</param>
    public DatabaseInitializer(IDbConnectionFactory connectionFactory, IHostEnvironment environment)
    {
        _connectionFactory = connectionFactory;
        _environment = environment;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        var schemaPath = Path.Combine(_environment.ContentRootPath, "schema.sql");
        if (!File.Exists(schemaPath))
        {
            throw new FileNotFoundException($"Schema file not found: {schemaPath}");
        }

        var script = await File.ReadAllTextAsync(schemaPath, ct);

        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = script;
        await command.ExecuteNonQueryAsync(ct);
    }
}

