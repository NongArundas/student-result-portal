using System.ComponentModel.DataAnnotations;

namespace StudentResultPortal.DTOs.Reports;

public class UpdateReportRequest
{
    [Required]
    [StringLength(20)]
    public string RollNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(15)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string ExamTerm { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999.99")]
    public decimal MarksObtained { get; set; }
}
