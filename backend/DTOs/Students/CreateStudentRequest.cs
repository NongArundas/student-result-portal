using System.ComponentModel.DataAnnotations;

namespace StudentResultPortal.DTOs.Students;

public class CreateStudentRequest
{
    [Required]
    [StringLength(20)]
    public string RollNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ClassName { get; set; } = string.Empty;
}
