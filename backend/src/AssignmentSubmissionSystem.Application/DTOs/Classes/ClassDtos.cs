namespace AssignmentSubmissionSystem.Application.DTOs.Classes;

public record CreateClassRequest(string Name);

public record ClassResponse(int Id, string Name);
