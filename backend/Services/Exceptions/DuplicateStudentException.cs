namespace StudentResultPortal.Services.Exceptions;

public sealed class DuplicateStudentException(string rollNumber)
    : InvalidOperationException($"A student with roll number '{rollNumber}' already exists.");
