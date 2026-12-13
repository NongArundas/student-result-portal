using Microsoft.EntityFrameworkCore;
using StudentResultPortal.Data;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;

namespace StudentResultPortal.Repositories.Implementations;

public class ReportRepository(AppDbContext context) : IReportRepository
{
    private readonly AppDbContext _context = context;

    public Task<Report?> GetByIdAsync(int reportId) =>
        _context.Reports
            .AsNoTracking()
            .Include(report => report.Student)
            .Include(report => report.Subject)
            .FirstOrDefaultAsync(report => report.ReportId == reportId);

    public async Task<IEnumerable<Report>> GetStudentReportsByTermAsync(
        string rollNumber,
        string examTerm) =>
        await _context.Reports
            .AsNoTracking()
            .Include(report => report.Student)
            .Include(report => report.Subject)
            .Where(report =>
                report.Student.RollNumber == rollNumber &&
                report.ExamTerm == examTerm)
            .OrderBy(report => report.Subject.SubjectCode)
            .ToListAsync();

    public Task<bool> ExistsAsync(
        int studentId,
        int subjectId,
        string examTerm,
        int? excludedReportId = null)
    {
        IQueryable<Report> query = _context.Reports
            .Where(report =>
                report.StudentId == studentId &&
                report.SubjectId == subjectId &&
                report.ExamTerm == examTerm);

        if (excludedReportId.HasValue)
            query = query.Where(report => report.ReportId != excludedReportId.Value);

        return query.AnyAsync();
    }

    public async Task AddAsync(Report report)
    {
        await _context.Reports.AddAsync(report);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Report report)
    {
        _context.Entry(report).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}
