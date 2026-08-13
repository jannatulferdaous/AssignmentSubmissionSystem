namespace AssignmentSubmissionSystem.Application.DTOs.Enrollments;

/// <summary>Admin-only: enrolls a student into a class.</summary>
public record CreateEnrollmentRequest(int StudentId, int ClassId);

public record EnrollmentResponse(int Id, int StudentId, string StudentName, int ClassId, string ClassName);
