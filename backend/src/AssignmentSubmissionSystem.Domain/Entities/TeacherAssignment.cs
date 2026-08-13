namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// Join entity: which Teacher is assigned to teach which Subject
/// (a Subject already belongs to one Class, so this transitively
/// determines which class/subject combinations a teacher can create
/// assignments for).
/// </summary>
public class TeacherAssignment
{
    public int Id { get; set; }

    public int TeacherId { get; set; }
    public User Teacher { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
}
