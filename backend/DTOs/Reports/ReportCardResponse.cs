namespace StudentResultPortal.DTOs.Reports;

public class ReportCardResponse
{
    public string RollNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string ExamTerm { get; set; } = string.Empty;
    public IReadOnlyList<SubjectMarkResponse> Subjects { get; set; } = [];
    public ReportSummaryResponse Summary { get; set; } = new();
}
