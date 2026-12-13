namespace StudentResultPortal.DTOs.Reports;

public class ReportSummaryResponse
{
    public decimal TotalObtained { get; set; }
    public int TotalMax { get; set; }
    public decimal Percentage { get; set; }
    public string OverallGrade { get; set; } = string.Empty;
    public string ResultStatus { get; set; } = string.Empty;
}
