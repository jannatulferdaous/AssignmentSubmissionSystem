namespace AssignmentSubmissionSystem.Application.DTOs.Submissions;

public record GradeSubmissionRequest(int Marks, string? Feedback, string Status);

public record SubmissionResponse(
    int Id,
    int AssignmentId,
    string AssignmentTitle,
    int StudentId,
    string StudentName,
    string? TextAnswer,
    string? FileName,
    bool HasFile,
    string Status,
    int? Marks,
    int MaxMarks,
    string? Feedback,
    DateTime SubmittedAt,
    DateTime? UpdatedAt,
    DateTime? GradedAt
);
