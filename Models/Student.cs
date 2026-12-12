using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StudentResultPortal.Models;

[Table("students")]
[Index("RollNumber", Name = "students_roll_number_key", IsUnique = true)]
public partial class Student
{
    [Key]
    [Column("student_id")]
    public int StudentId { get; set; }

    [Column("roll_number")]
    [StringLength(20)]
    public string RollNumber { get; set; } = null!;

    [Column("full_name")]
    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [Column("class_name")]
    [StringLength(20)]
    public string ClassName { get; set; } = null!;

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("Student")]
    public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
}
