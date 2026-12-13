using StudentResultPortal.Models;

namespace StudentResultPortal.Repositories.Interfaces;

public interface IReportRepository
{
    Task<Report?> GetByIdAsync(int reportId);
    Task<IEnumerable<Report>> GetStudentReportsByTermAsync(string rollNumber, string examTerm);
    Task<bool> ExistsAsync(
        int studentId,
        int subjectId,
        string examTerm,
        int? excludedReportId = null);
    Task AddAsync(Report report);
    Task UpdateAsync(Report report);
}
