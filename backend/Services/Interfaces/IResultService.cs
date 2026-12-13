using StudentResultPortal.DTOs.Reports;

namespace StudentResultPortal.Services.Interfaces;

public interface IResultService
{
    Task<ReportResponse> CreateReportAsync(CreateReportRequest request);
    Task<ReportResponse?> UpdateReportAsync(int reportId, UpdateReportRequest request);
    Task<ReportCardResponse?> GenerateReportCardAsync(string rollNumber, string examTerm);
}
