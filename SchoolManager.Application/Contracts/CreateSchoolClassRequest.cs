namespace SchoolManager.Application.Contracts;

/// <summary>
/// Запрос на создание класса.
/// </summary>
public class CreateSchoolClassRequest
{
    /// <summary>
    /// Идентификатор школы, к которой относится класс.
    /// </summary>
    public int SchoolId { get; set; }

    /// <summary>
    /// Название класса.
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
