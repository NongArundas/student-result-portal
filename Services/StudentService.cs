using StudentResultPortal.DTOs.Students;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Services;

public class StudentService(IStudentRepository studentRepository) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(string? className = null)
    {
        var students = await studentRepository.GetAllAsync(className);
        return students.Select(ToResponse).ToList();
    }

    public async Task<StudentResponse?> GetByRollNumberAsync(string rollNumber)
    {
        var student = await studentRepository.GetByRollNumberAsync(rollNumber);
        return student is null ? null : ToResponse(student);
    }

    public async Task<StudentResponse> CreateAsync(CreateStudentRequest request)
    {
        if (await studentRepository.ExistsByRollNumberAsync(request.RollNumber))
            throw new InvalidOperationException(
                $"A student with roll number '{request.RollNumber}' already exists.");

        var student = new Student
        {
            RollNumber = request.RollNumber,
            FullName = request.FullName,
            ClassName = request.ClassName
        };

        await studentRepository.CreateAsync(student);
        return ToResponse(student);
    }

    public async Task<StudentResponse> UpdateAsync(
        string currentRollNumber,
        UpdateStudentRequest request)
    {
        var student = await studentRepository.GetByRollNumberAsync(currentRollNumber)
            ?? throw new KeyNotFoundException(
                $"Student with roll number '{currentRollNumber}' was not found.");

        if (await studentRepository.ExistsByRollNumberAsync(
                request.RollNumber,
                student.StudentId))
        {
            throw new InvalidOperationException(
                $"A student with roll number '{request.RollNumber}' already exists.");
        }

        student.RollNumber = request.RollNumber;
        student.FullName = request.FullName;
        student.ClassName = request.ClassName;

        await studentRepository.UpdateAsync(student);
        return ToResponse(student);
    }

    private static StudentResponse ToResponse(Student student) => new()
    {
        StudentId = student.StudentId,
        RollNumber = student.RollNumber,
        FullName = student.FullName,
        ClassName = student.ClassName,
        CreatedAt = student.CreatedAt
    };
}
