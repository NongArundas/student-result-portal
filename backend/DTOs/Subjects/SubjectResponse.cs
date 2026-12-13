namespace StudentResultPortal.DTOs.Subjects;

public class SubjectResponse
{
    public int SubjectId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int MaxMarks { get; set; }
    public int PassMarks { get; set; }
}
