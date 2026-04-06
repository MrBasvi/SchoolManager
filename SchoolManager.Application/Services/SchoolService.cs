using SchoolManager.Application.Contracts;
using SchoolManager.Domain.Abstractions;
using SchoolManager.Domain.Models;

namespace SchoolManager.Application.Services;

/// <summary>
/// Сервис прикладного слоя для работы со школами.
/// </summary>
public class SchoolService
{
    private readonly IRepository<School> _schoolRepository;

    /// <summary>
    /// Инициализирует сервис школ.
    /// </summary>
    /// <param name="schoolRepository">Репозиторий школ.</param>
    public SchoolService(IRepository<School> schoolRepository)
    {
        _schoolRepository = schoolRepository;
    }

    public Task<List<School>> GetAllAsync(CancellationToken ct = default)
        => _schoolRepository.GetAllAsync(ct);

    public Task<School?> GetByIdAsync(int id, CancellationToken ct = default)
        => _schoolRepository.GetByIdAsync(id, ct);

    public async Task<School> CreateAsync(CreateSchoolRequest request, CancellationToken ct = default)
    {
        var school = new School
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim()
        };

        school.Id = await _schoolRepository.InsertAsync(school, ct);
        return school;
    }

    public Task<bool> UpdateAsync(int id, UpdateSchoolRequest request, CancellationToken ct = default)
    {
        var school = new School
        {
            Id = id,
            Name = request.Name.Trim(),
            Address = request.Address.Trim()
        };

        return _schoolRepository.UpdateAsync(school, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => _schoolRepository.DeleteAsync(id, ct);
}
