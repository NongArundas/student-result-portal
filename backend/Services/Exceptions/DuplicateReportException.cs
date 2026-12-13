namespace StudentResultPortal.Services.Exceptions;

public sealed class DuplicateReportException(string rollNumber, string subjectCode, string examTerm)
    : InvalidOperationException(
        $"Marks for '{subjectCode}' in '{examTerm}' are already recorded for '{rollNumber}'.");
