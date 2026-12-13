using StudentResultPortal.DTOs.Subjects;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;
using StudentResultPortal.Services.Exceptions;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Services.Implementations;

public class SubjectService(ISubjectRepository subjectRepository) : ISubjectService
{
    public async Task<IEnumerable<SubjectResponse>> GetAllAsync()
    {
        var subjects = await subjectRepository.GetAllAsync();
        return subjects.Select(ToResponse).ToList();
    }

    public async Task<SubjectResponse?> GetByCodeAsync(string subjectCode)
    {
        var normalizedCode = NormalizeCode(subjectCode);
        var subject = await subjectRepository.GetBySubjectCodeAsync(normalizedCode);
        return subject is null ? null : ToResponse(subject);
    }

    public async Task<SubjectResponse> CreateAsync(CreateSubjectRequest request)
    {
        ValidatePassMarks(request.PassMarks, request.MaxMarks);

        var subjectCode = NormalizeCode(request.SubjectCode);
        if (await subjectRepository.ExistsBySubjectCodeAsync(subjectCode))
            throw new DuplicateSubjectException(subjectCode);

        var subject = new Subject
        {
            SubjectCode = subjectCode,
            SubjectName = request.SubjectName.Trim(),
            MaxMarks = request.MaxMarks,
            PassMarks = request.PassMarks
        };

        await subjectRepository.CreateAsync(subject);
        return ToResponse(subject);
    }

    public async Task<SubjectResponse?> UpdateAsync(
        string subjectCode,
        UpdateSubjectRequest request)
    {
        ValidatePassMarks(request.PassMarks, request.MaxMarks);

        var existing = await subjectRepository.GetBySubjectCodeAsync(NormalizeCode(subjectCode));
        if (existing is null)
            return null;

        var newSubjectCode = NormalizeCode(request.SubjectCode);
        if (await subjectRepository.ExistsBySubjectCodeAsync(
                newSubjectCode,
                existing.SubjectId))
        {
            throw new DuplicateSubjectException(newSubjectCode);
        }

        existing.SubjectCode = newSubjectCode;
        existing.SubjectName = request.SubjectName.Trim();
        existing.MaxMarks = request.MaxMarks;
        existing.PassMarks = request.PassMarks;

        await subjectRepository.UpdateAsync(existing);
        return ToResponse(existing);
    }

    private static void ValidatePassMarks(int passMarks, int maxMarks)
    {
        if (passMarks > maxMarks)
            throw new ArgumentException("PassMarks cannot exceed MaxMarks.");
    }

    private static string NormalizeCode(string subjectCode) =>
        subjectCode.Trim().ToUpperInvariant();

    private static SubjectResponse ToResponse(Subject subject) => new()
    {
        SubjectId = subject.SubjectId,
        SubjectCode = subject.SubjectCode,
        SubjectName = subject.SubjectName,
        MaxMarks = subject.MaxMarks,
        PassMarks = subject.PassMarks
    };
}
