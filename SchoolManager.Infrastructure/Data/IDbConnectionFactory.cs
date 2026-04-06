using System.Data.Common;

namespace SchoolManager.Infrastructure.Data;

/// <summary>
/// Контракт фабрики для создания открытого подключения к базе данных.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Создает и открывает подключение к базе данных.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Открытое подключение.</returns>
    Task<DbConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
}