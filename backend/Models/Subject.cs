using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudentResultPortal.Models;

[Table("subjects")]
[Index("SubjectCode", Name = "subjects_subject_code_key", IsUnique = true)]
public partial class Subject
{
    [Key]
    [Column("subject_id")]
    public int SubjectId { get; set; }

    [Column("subject_code")]
    [StringLength(15)]
    public string SubjectCode { get; set; } = null!;

    [Column("subject_name")]
    [StringLength(100)]
    public string SubjectName { get; set; } = null!;

    [Column("max_marks")]
    public int MaxMarks { get; set; }

    [Column("pass_marks")]
    public int PassMarks { get; set; }

    [InverseProperty("Subject")]
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
