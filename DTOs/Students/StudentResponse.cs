namespace StudentResultPortal.DTOs.Students;

public class StudentResponse
{
    public int StudentId { get; set; }
    public string RollNumber { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
}
