using Microsoft.AspNetCore.Mvc;
using SchoolManager.Application.Contracts;
using SchoolManager.Application.Services;

namespace SchoolManager.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
/// <summary>
/// Предоставляет CRUD-эндпоинты для учеников.
/// </summary>
public class StudentsController : ControllerBase
{
    private readonly StudentService _service;

    /// <summary>
    /// Инициализирует контроллер учеников.
    /// </summary>
    /// <param name="service">Сервис работы с учениками.</param>
    public StudentsController(StudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var students = await _service.GetAllAsync(ct);
        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        var student = await _service.GetByIdAsync(id, ct);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        if (request.ClassId <= 0 || string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return BadRequest(new { message = "ClassId, FirstName and LastName are required." });
        }

        try
        {
            var student = await _service.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest request, CancellationToken ct)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be greater than 0." });
        }

        if (request.ClassId <= 0 || string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return BadRequest(new { message = "ClassId, FirstName and LastName are required." });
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

