namespace StudentResultPortal.DTOs.Reports;

public class SubjectMarkResponse
{
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public decimal MarksObtained { get; set; }
    public int MaxMarks { get; set; }
    public int PassMarks { get; set; }
    public string Status { get; set; } = string.Empty;
}
