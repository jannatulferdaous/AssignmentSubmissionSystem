namespace AssignmentSubmissionSystem.Application.DTOs.Users;

/// <summary>Admin-only: creates an Admin, Teacher, or Student account.</summary>
public record CreateUserRequest(
    string FullName,
    string Email,
    string Password,
    string Role   // "Admin" | "Teacher" | "Student" — validated against the UserRole enum in the controller
);

public record UserResponse(
    int Id,
    string FullName,
    string Email,
    string Role,
    DateTime CreatedAt
);
