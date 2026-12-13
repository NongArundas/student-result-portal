using Microsoft.EntityFrameworkCore;
using StudentResultPortal.Data;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;

namespace StudentResultPortal.Repositories.Implementations;

public class SubjectRepository : ISubjectRepository
{
    private readonly AppDbContext _context;

    public SubjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Subject>> GetAllAsync()
    {
        return await _context.Subjects
            .AsNoTracking()
            .OrderBy(subject => subject.SubjectCode)
            .ToListAsync();
    }

    public Task<Subject?> GetBySubjectCodeAsync(string subjectCode) =>
        _context.Subjects
            .AsNoTracking()
            .FirstOrDefaultAsync(subject => subject.SubjectCode == subjectCode);

    public Task<bool> ExistsBySubjectCodeAsync(
        string subjectCode,
        int? excludedSubjectId = null)
    {
        IQueryable<Subject> query = _context.Subjects
            .Where(subject => subject.SubjectCode == subjectCode);

        if (excludedSubjectId.HasValue)
            query = query.Where(subject => subject.SubjectId != excludedSubjectId.Value);

        return query.AnyAsync();
    }

    public async Task CreateAsync(Subject subject)
    {
        await _context.Subjects.AddAsync(subject);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subject subject)
    {
        _context.Entry(subject).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}
