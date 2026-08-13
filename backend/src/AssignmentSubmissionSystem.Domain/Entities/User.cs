using AssignmentSubmissionSystem.Domain.Enums;

namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// A single table holds Admin, Teacher, and Student accounts, distinguished by Role.
/// All accounts are created by an Admin — there is no public self-registration.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Populated only for Students — the classes this student is enrolled in.
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    // Populated only for Teachers — the subjects this teacher is assigned to teach.
    public ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
}
