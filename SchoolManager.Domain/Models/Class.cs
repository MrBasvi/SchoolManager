using SchoolManager.Domain.Abstractions;

namespace SchoolManager.Domain.Models;

/// <summary>
/// Представляет сущность класса, связанного со школой.
/// </summary>
public class Class : IEntity
{
    public int Id { get; set; }
    public int SchoolId { get; set; }
    public string Name { get; set; } = string.Empty;
}


