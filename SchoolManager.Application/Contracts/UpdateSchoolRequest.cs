namespace SchoolManager.Application.Contracts;

/// <summary>
/// Запрос на обновление школы.
/// </summary>
public class UpdateSchoolRequest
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
