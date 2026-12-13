namespace StudentResultPortal.Services.Exceptions;

public sealed class DuplicateSubjectException(string subjectCode)
    : InvalidOperationException($"Subject code '{subjectCode}' already exists.");
