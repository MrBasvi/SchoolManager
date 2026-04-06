using Microsoft.AspNetCore.Mvc;
using SchoolManager.Application.Contracts;
using SchoolManager.Application.Services;

namespace SchoolManager.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Предоставляет CRUD-эндпоинты для классов.
/// </summary>
public class ClassesController : ControllerBase
{
    private readonly ClassService _service;

    /// <summary>
    /// Инициализирует контроллер классов.
    /// </summary>
    /// <param name="service">Сервис работы с классами.</param>
    public ClassesController(ClassService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var classes = await _service.GetAllAsync(ct);
        return Ok(classes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        var schoolClass = await _service.GetByIdAsync(id, ct);
        return schoolClass is null ? NotFound() : Ok(schoolClass);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSchoolClassRequest request, CancellationToken ct)
    {
        if (request.SchoolId <= 0 || string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "SchoolId and Name are required." });
        }

        try
        {
            var schoolClass = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = schoolClass.Id }, schoolClass);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSchoolClassRequest request, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        if (request.SchoolId <= 0 || string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "SchoolId and Name are required." });
        }

        try
        {
            var updated = await _service.UpdateAsync(id, request, ct);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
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

