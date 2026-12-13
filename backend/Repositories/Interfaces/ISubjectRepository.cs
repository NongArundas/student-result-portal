using System;
using StudentResultPortal.Models;

namespace StudentResultPortal.Repositories.Interfaces;

public interface ISubjectRepository
{
    Task<IReadOnlyList<Subject>> GetAllAsync();
    Task<Subject?> GetBySubjectCodeAsync(string subjectCode);
    Task<bool> ExistsBySubjectCodeAsync(string subjectCode, int? excludedSubjectId = null);
    Task CreateAsync(Subject subject);
    Task UpdateAsync(Subject subject);
}
