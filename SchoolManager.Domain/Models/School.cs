using SchoolManager.Domain.Abstractions;

namespace SchoolManager.Domain.Models;

/// <summary>
/// Представляет сущность школы.
/// </summary>
public class School : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}


