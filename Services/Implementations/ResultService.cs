using StudentResultPortal.DTOs.Reports;
using StudentResultPortal.Models;
using StudentResultPortal.Repositories.Interfaces;
using StudentResultPortal.Services.Exceptions;
using StudentResultPortal.Services.Interfaces;

namespace StudentResultPortal.Services.Implementations;

public class ResultService(
    IReportRepository reportRepository,
    IStudentRepository studentRepository,
    ISubjectRepository subjectRepository) : IResultService
{
    public async Task<ReportResponse> CreateReportAsync(CreateReportRequest request)
    {
        var rollNumber = request.RollNumber.Trim();
        var subjectCode = NormalizeCode(request.SubjectCode);
        var examTerm = request.ExamTerm.Trim();

        var student = await studentRepository.GetByRollNumberAsync(rollNumber)
            ?? throw new KeyNotFoundException($"Student '{rollNumber}' was not found.");

        var subject = await subjectRepository.GetBySubjectCodeAsync(subjectCode)
            ?? throw new KeyNotFoundException($"Subject '{subjectCode}' was not found.");

        ValidateMarks(request.MarksObtained, subject.MaxMarks);

        if (await reportRepository.ExistsAsync(student.StudentId, subject.SubjectId, examTerm))
            throw new DuplicateReportException(rollNumber, subjectCode, examTerm);

        var report = new Report
        {
            StudentId = student.StudentId,
            SubjectId = subject.SubjectId,
            ExamTerm = examTerm,
            MarksObtained = request.MarksObtained
        };

        await reportRepository.AddAsync(report);
        return ToResponse(report, student, subject);
    }

    public async Task<ReportResponse?> UpdateReportAsync(
        int reportId,
        UpdateReportRequest request)
    {
        var report = await reportRepository.GetByIdAsync(reportId);
        if (report is null)
            return null;

        var rollNumber = request.RollNumber.Trim();
        var subjectCode = NormalizeCode(request.SubjectCode);
        var examTerm = request.ExamTerm.Trim();

        var student = await studentRepository.GetByRollNumberAsync(rollNumber)
            ?? throw new KeyNotFoundException($"Student '{rollNumber}' was not found.");

        var subject = await subjectRepository.GetBySubjectCodeAsync(subjectCode)
            ?? throw new KeyNotFoundException($"Subject '{subjectCode}' was not found.");

        ValidateMarks(request.MarksObtained, subject.MaxMarks);

        if (await reportRepository.ExistsAsync(
                student.StudentId,
                subject.SubjectId,
                examTerm,
                report.ReportId))
        {
            throw new DuplicateReportException(rollNumber, subjectCode, examTerm);
        }

        report.StudentId = student.StudentId;
        report.SubjectId = subject.SubjectId;
        report.ExamTerm = examTerm;
        report.MarksObtained = request.MarksObtained;

        await reportRepository.UpdateAsync(report);
        return ToResponse(report, student, subject);
    }

    public async Task<ReportCardResponse?> GenerateReportCardAsync(
        string rollNumber,
        string examTerm)
    {
        var normalizedRollNumber = rollNumber.Trim();
        var normalizedExamTerm = examTerm.Trim();
        var reports = (await reportRepository.GetStudentReportsByTermAsync(
            normalizedRollNumber,
            normalizedExamTerm)).ToList();

        if (reports.Count == 0)
            return null;

        var student = reports[0].Student;
        var subjectMarks = reports.Select(report => new SubjectMarkResponse
        {
            SubjectCode = report.Subject.SubjectCode,
            SubjectName = report.Subject.SubjectName,
            MarksObtained = report.MarksObtained,
            MaxMarks = report.Subject.MaxMarks,
            PassMarks = report.Subject.PassMarks,
            Status = report.MarksObtained >= report.Subject.PassMarks ? "PASS" : "FAIL"
        }).ToList();

        var totalObtained = subjectMarks.Sum(subject => subject.MarksObtained);
        var totalMax = subjectMarks.Sum(subject => subject.MaxMarks);
        var percentage = totalMax > 0
            ? Math.Round(totalObtained / totalMax * 100, 2)
            : 0;
        var hasFailedAnySubject = subjectMarks.Any(subject => subject.Status == "FAIL");

        var overallGrade = hasFailedAnySubject ? "F" : percentage switch
        {
            >= 90 => "A+",
            >= 75 => "A",
            >= 60 => "B",
            >= 45 => "C",
            _ => "D"
        };

        return new ReportCardResponse
        {
            RollNumber = student.RollNumber,
            FullName = student.FullName,
            ClassName = student.ClassName,
            ExamTerm = normalizedExamTerm,
            Subjects = subjectMarks,
            Summary = new ReportSummaryResponse
            {
                TotalObtained = totalObtained,
                TotalMax = totalMax,
                Percentage = percentage,
                OverallGrade = overallGrade,
                ResultStatus = hasFailedAnySubject ? "FAIL" : "PASS"
            }
        };
    }

    private static void ValidateMarks(decimal marksObtained, int maxMarks)
    {
        var allowedMaximum = Math.Min(maxMarks, 999.99m);
        if (marksObtained < 0 || marksObtained > allowedMaximum)
            throw new ArgumentException(
                $"Marks must be between 0 and {allowedMaximum} for this subject.");
    }

    private static string NormalizeCode(string subjectCode) =>
        subjectCode.Trim().ToUpperInvariant();

    private static ReportResponse ToResponse(Report report, Student student, Subject subject) => new()
    {
        ReportId = report.ReportId,
        StudentId = student.StudentId,
        RollNumber = student.RollNumber,
        StudentName = student.FullName,
        SubjectId = subject.SubjectId,
        SubjectCode = subject.SubjectCode,
        SubjectName = subject.SubjectName,
        ExamTerm = report.ExamTerm,
        MarksObtained = report.MarksObtained
    };
}
