using StudentResultPortal.DTOs.Subjects;

namespace StudentResultPortal.Services.Interfaces;

public interface ISubjectService
{
    Task<IEnumerable<SubjectResponse>> GetAllAsync();
    Task<SubjectResponse?> GetByCodeAsync(string subjectCode);
    Task<SubjectResponse> CreateAsync(CreateSubjectRequest request);
    Task<SubjectResponse?> UpdateAsync(string subjectCode, UpdateSubjectRequest request);
}
