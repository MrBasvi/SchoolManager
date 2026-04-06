namespace SchoolManager.Application.Contracts;

/// <summary>
/// Запрос на создание школы.
/// </summary>
public class CreateSchoolRequest
{
    /// <summary>
    /// Название школы.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Адрес школы.
    /// </summary>
    public string Address { get; set; } = string.Empty;
}
