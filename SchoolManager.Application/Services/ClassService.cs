using SchoolManager.Application.Contracts;
using SchoolManager.Domain.Abstractions;
using SchoolManager.Domain.Models;

namespace SchoolManager.Application.Services;

/// <summary>
/// Сервис прикладного слоя для работы с классами.
/// </summary>
public class ClassService
{
    private readonly IRepository<Class> _classRepository;
    private readonly IRepository<School> _schoolRepository;

    /// <summary>
    /// Инициализирует сервис классов.
    /// </summary>
    /// <param name="classRepository">Репозиторий классов.</param>
    /// <param name="schoolRepository">Репозиторий школ.</param>
    public ClassService(IRepository<Class> classRepository, IRepository<School> schoolRepository)
    {
        _classRepository = classRepository;
        _schoolRepository = schoolRepository;
    }

    public Task<List<Class>> GetAllAsync(CancellationToken ct = default)
        => _classRepository.GetAllAsync(ct);

    public Task<Class?> GetByIdAsync(int id, CancellationToken ct = default)
        => _classRepository.GetByIdAsync(id, ct);

    public async Task<Class> CreateAsync(CreateSchoolClassRequest request, CancellationToken ct = default)
    {
        var schoolExists = await _schoolRepository.GetByIdAsync(request.SchoolId, ct);
        if (schoolExists is null)
        {
            throw new InvalidOperationException("School does not exist.");
        }

        var schoolClass = new Class
        {
            SchoolId = request.SchoolId,
            Name = request.Name.Trim()
        };

        schoolClass.Id = await _classRepository.InsertAsync(schoolClass, ct);
        return schoolClass;
    }

    public async Task<bool> UpdateAsync(int id, UpdateSchoolClassRequest request, CancellationToken ct = default)
    {
        var schoolExists = await _schoolRepository.GetByIdAsync(request.SchoolId, ct);
        if (schoolExists is null)
        {
            throw new InvalidOperationException("School does not exist.");
        }

        var schoolClass = new Class
        {
            Id = id,
            SchoolId = request.SchoolId,
            Name = request.Name.Trim()
        };

        return await _classRepository.UpdateAsync(schoolClass, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => _classRepository.DeleteAsync(id, ct);
}
