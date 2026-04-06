using SchoolManager.Domain.Abstractions;

namespace SchoolManager.Infrastructure.Data;

/// <summary>
/// Обобщенный репозиторий SQLite на базе примитивов ADO.NET.
/// </summary>
public class SqliteRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IEntity, new()
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IEntityMapper<TEntity> _mapper;

    /// <summary>
    /// Инициализирует репозиторий SQLite для конкретной сущности.
    /// </summary>
    /// <param name="connectionFactory">Фабрика подключений к базе данных.</param>
    /// <param name="mapper">Маппер сущности.</param>
    public SqliteRepository(
        IDbConnectionFactory connectionFactory,
        IEntityMapper<TEntity> mapper)
    {
        _connectionFactory = connectionFactory;
        _mapper = mapper;
    }

    public async Task<List<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {_mapper.SelectColumns} FROM {_mapper.TableName};";

        await using var reader = await command.ExecuteReaderAsync(ct);
        var result = new List<TEntity>();

        while (await reader.ReadAsync(ct))
        {
            result.Add(_mapper.Map(reader));
        }

        return result;
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {_mapper.SelectColumns} FROM {_mapper.TableName} WHERE Id = @id LIMIT 1;";

        AddParameter(command, "@id", id);

        await using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return _mapper.Map(reader);
        }

        return null;
    }

    public async Task<int> InsertAsync(TEntity entity, CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = _mapper.InsertSql;
        _mapper.AddInsertParameters(command, entity);

        var scalar = await command.ExecuteScalarAsync(ct);
        if (scalar is null || scalar is DBNull)
        {
            throw new InvalidOperationException($"Insert failed for '{typeof(TEntity).Name}'.");
        }

        return Convert.ToInt32(scalar);
    }

    public async Task<bool> UpdateAsync(TEntity entity, CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = _mapper.UpdateSql;
        _mapper.AddUpdateParameters(command, entity);

        var affected = await command.ExecuteNonQueryAsync(ct);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var connection = await _connectionFactory.CreateOpenConnectionAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = $"DELETE FROM {_mapper.TableName} WHERE Id = @id;";

        AddParameter(command, "@id", id);

        var affected = await command.ExecuteNonQueryAsync(ct);
        return affected > 0;
    }

    private static void AddParameter(System.Data.Common.DbCommand command, string parameterName, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}

