using Microsoft.EntityFrameworkCore;
using StudentResultPortal.Data;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;

namespace StudentResultPortal.Repositories.Implementations;

public class StudentRepository(AppDbContext context) : IStudentRepository
{
    private readonly AppDbContext _context = context;

    public async Task<IReadOnlyList<Student>> GetAllAsync(string? className = null)
    {
        IQueryable<Student> query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(className))
            query = query.Where(student => student.ClassName == className);

        return await query.OrderBy(student => student.RollNumber).ToListAsync();
    }

    public Task<Student?> GetByRollNumberAsync(string rollNumber) =>
        _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(student => student.RollNumber == rollNumber);

    public Task<bool> ExistsByRollNumberAsync(string rollNumber, int? excludedStudentId = null)
    {
        IQueryable<Student> query = _context.Students
            .Where(student => student.RollNumber == rollNumber);

        if (excludedStudentId.HasValue)
            query = query.Where(student => student.StudentId != excludedStudentId.Value);

        return query.AnyAsync();
    }

    public async Task CreateAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Entry(student).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}