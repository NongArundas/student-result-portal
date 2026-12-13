using System;
using StudentResultPortal.Models;

namespace StudentResultPortal.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(string? className = null);
    Task<Student?> GetByRollNumberAsync(string rollNumber);
    Task<bool> ExistsByRollNumberAsync(string rollNumber, int? excludedStudentId = null);
    Task CreateAsync(Student student);
    Task UpdateAsync(Student student);
}
