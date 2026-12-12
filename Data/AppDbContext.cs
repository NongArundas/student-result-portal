using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StudentResultPortal.Models;

namespace StudentResultPortal.Data;

public partial class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("reports_pkey");

            entity.Property(e => e.ReportId).UseIdentityAlwaysColumn();

            entity.HasOne(d => d.Student).WithMany(p => p.Reports).HasConstraintName("reports_student_id_fkey");

            entity.HasOne(d => d.Subject).WithMany(p => p.Reports)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("reports_subject_id_fkey");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("students_pkey");

            entity.Property(e => e.StudentId).UseIdentityAlwaysColumn();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("subjects_pkey");

            entity.Property(e => e.SubjectId).UseIdentityAlwaysColumn();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
