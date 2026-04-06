using Microsoft.AspNetCore.Mvc;
using SchoolManager.Application.Contracts;
using SchoolManager.Application.Services;

namespace SchoolManager.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Предоставляет CRUD-эндпоинты для школ.
/// </summary>
public class SchoolsController : ControllerBase
{
    private readonly SchoolService _service;

    /// <summary>
    /// Инициализирует контроллер школ.
    /// </summary>
    /// <param name="service">Сервис работы со школами.</param>
    public SchoolsController(SchoolService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var schools = await _service.GetAllAsync(ct);
        return Ok(schools);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        var school = await _service.GetByIdAsync(id, ct);
        return school is null ? NotFound() : Ok(school);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSchoolRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Address))
        {
            return BadRequest(new { message = "Name and Address are required." });
        }

        var school = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = school.Id }, school);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSchoolRequest request, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Address))
        {
            return BadRequest(new { message = "Name and Address are required." });
        }

        var updated = await _service.UpdateAsync(id, request, ct);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        var deleted = await _service.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}

