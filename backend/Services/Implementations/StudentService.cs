using StudentResultPortal.DTOs.Students;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;
using StudentResultPortal.Services.Exceptions;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Services.Implementations;

public class StudentService(IStudentRepository studentRepository) : IStudentService
{
    public async Task<IEnumerable<StudentResponse>> GetAllAsync(string? className = null)
    {
        var students = await studentRepository.GetAllAsync(className);
        return students.Select(ToResponse).ToList();
    }

    public async Task<StudentResponse?> GetByRollNumberAsync(string rollNumber)
    {
        var student = await studentRepository.GetByRollNumberAsync(rollNumber.Trim());
        return student is null ? null : ToResponse(student);
    }

    public async Task<StudentResponse> CreateAsync(CreateStudentRequest request)
    {
        var rollNumber = request.RollNumber.Trim();
        if (await studentRepository.ExistsByRollNumberAsync(rollNumber))
            throw new DuplicateStudentException(rollNumber);

        var student = new Student
        {
            RollNumber = rollNumber,
            FullName = request.FullName.Trim(),
            ClassName = request.ClassName.Trim()
        };

        await studentRepository.CreateAsync(student);
        return ToResponse(student);
    }

    public async Task<StudentResponse?> UpdateAsync(
        string currentRollNumber,
        UpdateStudentRequest request)
    {
        var student = await studentRepository.GetByRollNumberAsync(currentRollNumber.Trim());
        if (student is null)
            return null;

        var newRollNumber = request.RollNumber.Trim();
        if (await studentRepository.ExistsByRollNumberAsync(
                newRollNumber,
                student.StudentId))
        {
            throw new DuplicateStudentException(newRollNumber);
        }

        student.RollNumber = newRollNumber;
        student.FullName = request.FullName.Trim();
        student.ClassName = request.ClassName.Trim();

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
