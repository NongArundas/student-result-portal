using StudentResultPortal.DTOs.Students;

namespace StudentResultPortal.Services.Interfaces;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(string? className = null);
    Task<StudentResponse?> GetByRollNumberAsync(string rollNumber);
    Task<StudentResponse> CreateAsync(CreateStudentRequest request);
    Task<StudentResponse> UpdateAsync(string currentRollNumber, UpdateStudentRequest request);
}
