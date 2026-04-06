namespace SchoolManager.Application.Contracts;

/// <summary>
/// Запрос на обновление ученика.
/// </summary>
public class UpdateStudentRequest
{
    /// <summary>
    /// Идентификатор класса, к которому относится ученик.
    /// </summary>
    public int ClassId { get; set; }

    /// <summary>
    /// Имя ученика.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Фамилия ученика.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Дата рождения ученика.
    /// </summary>
    public DateOnly BirthDate { get; set; }
}
