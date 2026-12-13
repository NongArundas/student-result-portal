using Microsoft.AspNetCore.Mvc;
using StudentResultPortal.DTOs.Reports;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(IResultService resultService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ReportResponse>> Create(CreateReportRequest request)
    {
        var created = await resultService.CreateReportAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPut("{reportId:int}")]
    public async Task<ActionResult<ReportResponse>> Update(
        int reportId,
        UpdateReportRequest request)
    {
        var updated = await resultService.UpdateReportAsync(reportId, request);
        if (updated is null)
            return NotFound(new { message = $"Report entry with ID {reportId} not found." });

        return Ok(updated);
    }

    [HttpGet("card/{rollNumber}")]
    public async Task<ActionResult<ReportCardResponse>> GetReportCard(
        string rollNumber,
        [FromQuery] string term = "Final-2026")
    {
        var reportCard = await resultService.GenerateReportCardAsync(rollNumber, term);
        if (reportCard is null)
            return NotFound(new { message = $"No results found for '{rollNumber}' in term '{term}'." });

        return Ok(reportCard);
    }
}
