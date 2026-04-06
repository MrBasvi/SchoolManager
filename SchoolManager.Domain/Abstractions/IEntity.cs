namespace SchoolManager.Domain.Abstractions;

/// <summary>
/// Базовый контракт сущности с числовым идентификатором.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// </summary>
    int Id { get; set; }
}