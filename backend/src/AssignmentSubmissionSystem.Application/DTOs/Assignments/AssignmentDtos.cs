namespace AssignmentSubmissionSystem.Application.DTOs.Assignments;

public record CreateAssignmentRequest(
    string Title,
    string Description,
    DateTime Deadline,
    int MaxMarks,
    int SubjectId,
    bool PublishImmediately
);

public record UpdateAssignmentRequest(
    string Title,
    string Description,
    DateTime Deadline,
    int MaxMarks
);

public record SetAssignmentStatusRequest(string Status);

public record AssignmentResponse(
    int Id,
    string Title,
    string Description,
    DateTime Deadline,
    int MaxMarks,
    string Status,
    int SubjectId,
    string SubjectName,
    int ClassId,
    string ClassName,
    int TeacherId,
    string TeacherName,
    DateTime CreatedAt
);
