namespace StudentResultPortal.DTOs.Reports;

public class ReportResponse
{
    public int ReportId { get; set; }
    public int StudentId { get; set; }
    public string RollNumber { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string ExamTerm { get; set; } = string.Empty;
    public decimal MarksObtained { get; set; }
}
