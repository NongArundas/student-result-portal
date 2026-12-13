using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudentResultPortal.Models;

[Table("reports")]
[Index("StudentId", "SubjectId", "ExamTerm", Name = "uq_student_subject_term", IsUnique = true)]
public partial class Report
{
    [Key]
    [Column("report_id")]
    public int ReportId { get; set; }

    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("subject_id")]
    public int SubjectId { get; set; }

    [Column("exam_term")]
    [StringLength(30)]
    public string ExamTerm { get; set; } = null!;

    [Column("marks_obtained")]
    [Precision(5, 2)]
    public decimal MarksObtained { get; set; }

    [ForeignKey("StudentId")]
    [InverseProperty("Reports")]
    public virtual Student Student { get; set; } = null!;

    [ForeignKey("SubjectId")]
    [InverseProperty("Reports")]
    public virtual Subject Subject { get; set; } = null!;
}
