using System.Data.Common;
using SchoolManager.Domain.Abstractions;

namespace SchoolManager.Infrastructure.Data;

/// <summary>
/// Контракт маппера сущности для преобразования в SQL-команды и обратно.
/// </summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
public interface IEntityMapper<TEntity>
    where TEntity : class, IEntity, new()
{
    /// <summary>
    /// Имя таблицы в базе данных.
    /// </summary>
    string TableName { get; }

    /// <summary>
    /// Список колонок для SELECT-запроса.
    /// </summary>
    string SelectColumns { get; }

    /// <summary>
    /// SQL для вставки новой записи.
    /// </summary>
    string InsertSql { get; }

    /// <summary>
    /// SQL для обновления существующей записи.
    /// </summary>
    string UpdateSql { get; }

    /// <summary>
    /// Преобразует текущую строку ридера в сущность.
    /// </summary>
    /// <param name="reader">Ридер с данными строки.</param>
    /// <returns>Заполненная сущность.</returns>
    TEntity Map(DbDataReader reader);

    /// <summary>
    /// Добавляет параметры для INSERT-команды.
    /// </summary>
    /// <param name="command">Команда БД.</param>
    /// <param name="entity">Сущность с данными.</param>
    void AddInsertParameters(DbCommand command, TEntity entity);

    /// <summary>
    /// Добавляет параметры для UPDATE-команды.
    /// </summary>
    /// <param name="command">Команда БД.</param>
    /// <param name="entity">Сущность с данными.</param>
    void AddUpdateParameters(DbCommand command, TEntity entity);
}