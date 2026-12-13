using Microsoft.AspNetCore.Mvc;
using StudentResultPortal.DTOs.Subjects;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController(ISubjectService subjectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubjectResponse>>> GetAll()
    {
        var subjects = await subjectService.GetAllAsync();
        return Ok(subjects);
    }

    [HttpGet("{subjectCode}")]
    public async Task<ActionResult<SubjectResponse>> GetByCode(string subjectCode)
    {
        var subject = await subjectService.GetByCodeAsync(subjectCode);
        if (subject is null)
            return NotFound(new { message = $"Subject with code '{subjectCode}' not found." });

        return Ok(subject);
    }

    [HttpPost]
    public async Task<ActionResult<SubjectResponse>> Create(CreateSubjectRequest request)
    {
        var created = await subjectService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByCode), new { subjectCode = created.SubjectCode }, created);
    }

    [HttpPut("{subjectCode}")]
    public async Task<ActionResult<SubjectResponse>> Update(
        string subjectCode,
        UpdateSubjectRequest request)
    {
        var updated = await subjectService.UpdateAsync(subjectCode, request);
        if (updated is null)
            return NotFound(new { message = $"Subject with code '{subjectCode}' not found." });

        return Ok(updated);
    }
}
