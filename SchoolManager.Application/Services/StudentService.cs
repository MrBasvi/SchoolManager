using SchoolManager.Application.Contracts;
using SchoolManager.Domain.Abstractions;
using SchoolManager.Domain.Models;

namespace SchoolManager.Application.Services;

/// <summary>
/// Сервис прикладного слоя для работы с учениками.
/// </summary>
public class StudentService
{
    private readonly IRepository<Student> _studentRepository;
    private readonly IRepository<Class> _classRepository;

    /// <summary>
    /// Инициализирует сервис учеников.
    /// </summary>
    /// <param name="studentRepository">Репозиторий учеников.</param>
    /// <param name="classRepository">Репозиторий классов.</param>
    public StudentService(IRepository<Student> studentRepository, IRepository<Class> classRepository)
    {
        _studentRepository = studentRepository;
        _classRepository = classRepository;
    }

    public Task<List<Student>> GetAllAsync(CancellationToken ct = default)
        => _studentRepository.GetAllAsync(ct);

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
        => _studentRepository.GetByIdAsync(id, ct);

    public async Task<Student> CreateAsync(CreateStudentRequest request, CancellationToken ct = default)
    {
        var classExists = await _classRepository.GetByIdAsync(request.ClassId, ct);
        if (classExists is null)
        {
            throw new InvalidOperationException("Class does not exist.");
        }

        var student = new Student
        {
            ClassId = request.ClassId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            BirthDate = request.BirthDate
        };

        student.Id = await _studentRepository.InsertAsync(student, ct);
        return student;
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken ct = default)
    {
        var classExists = await _classRepository.GetByIdAsync(request.ClassId, ct);
        if (classExists is null)
        {
            throw new InvalidOperationException("Class does not exist.");
        }

        var student = new Student
        {
            Id = id,
            ClassId = request.ClassId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            BirthDate = request.BirthDate
        };

        return await _studentRepository.UpdateAsync(student, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => _studentRepository.DeleteAsync(id, ct);
}
