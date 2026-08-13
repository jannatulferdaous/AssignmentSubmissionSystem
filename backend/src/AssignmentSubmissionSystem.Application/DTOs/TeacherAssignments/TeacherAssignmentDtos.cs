namespace AssignmentSubmissionSystem.Application.DTOs.TeacherAssignments;

/// <summary>Admin-only: assigns a teacher to teach a subject.</summary>
public record CreateTeacherAssignmentRequest(int TeacherId, int SubjectId);

public record TeacherAssignmentResponse(
    int Id,
    int TeacherId,
    string TeacherName,
    int SubjectId,
    string SubjectName,
    int ClassId,
    string ClassName
);
