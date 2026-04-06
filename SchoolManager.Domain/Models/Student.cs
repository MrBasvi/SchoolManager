using SchoolManager.Domain.Abstractions;

namespace SchoolManager.Domain.Models;

/// <summary>
/// Представляет сущность ученика, связанного с классом.
/// </summary>
public class Student : IEntity
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
}


