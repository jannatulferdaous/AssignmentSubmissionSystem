namespace AssignmentSubmissionSystem.Application.DTOs.Subjects;

public record CreateSubjectRequest(string Name, int ClassId);

public record SubjectResponse(int Id, string Name, int ClassId, string ClassName);
