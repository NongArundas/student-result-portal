using Microsoft.AspNetCore.Mvc;
using StudentResultPortal.DTOs.Students;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll(
        [FromQuery] string? className = null)
    {
        var students = await studentService.GetAllAsync(className);
        return Ok(students);
    }

    [HttpGet("{rollNumber}")]
    public async Task<ActionResult<StudentResponse>> GetByRollNumber(string rollNumber)
    {
        var student = await studentService.GetByRollNumberAsync(rollNumber);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create(CreateStudentRequest request)
    {
        var student = await studentService.CreateAsync(request);
        return CreatedAtAction(
            nameof(GetByRollNumber),
            new { rollNumber = student.RollNumber },
            student);
    }

    [HttpPut("{rollNumber}")]
    public async Task<ActionResult<StudentResponse>> Update(
        string rollNumber,
        UpdateStudentRequest request)
    {
        var student = await studentService.UpdateAsync(rollNumber, request);
        if (student is null)
            return NotFound(new { message = $"Student with roll number '{rollNumber}' not found." });

        return Ok(student);
    }
}
