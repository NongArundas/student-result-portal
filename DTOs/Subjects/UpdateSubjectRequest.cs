using System.ComponentModel.DataAnnotations;

namespace StudentResultPortal.DTOs.Subjects;

public class UpdateSubjectRequest : IValidatableObject
{
    [Required]
    [StringLength(15)]
    public string SubjectCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string SubjectName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaxMarks { get; set; }

    [Range(0, int.MaxValue)]
    public int PassMarks { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PassMarks > MaxMarks)
        {
            yield return new ValidationResult(
                "PassMarks cannot exceed MaxMarks.",
                new[] { nameof(PassMarks) });
        }
    }
}
