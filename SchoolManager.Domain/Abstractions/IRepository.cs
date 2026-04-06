namespace SchoolManager.Domain.Abstractions;

/// <summary>
/// Обобщенный контракт репозитория для CRUD-операций.
/// </summary>
/// <typeparam name="TEntity">Тип сущности.</typeparam>
public interface IRepository<TEntity>
    where TEntity : class, IEntity, new()
{
    /// <summary>
    /// Возвращает все сущности указанного типа.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task<List<TEntity>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Сущность, если найдена; иначе <see langword="null"/>.</returns>
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новую сущность.
    /// </summary>
    /// <param name="entity">Данные сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Идентификатор созданной сущности.</returns>
    Task<int> InsertAsync(TEntity entity, CancellationToken ct = default);

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    /// <param name="entity">Данные сущности для обновления.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns><see langword="true"/>, если запись обновлена.</returns>
    Task<bool> UpdateAsync(TEntity entity, CancellationToken ct = default);

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns><see langword="true"/>, если запись удалена.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}