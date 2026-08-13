namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// Join entity: a Student can be enrolled in multiple Classes, and a Class can
/// have multiple Students. This is what "view assignments assigned to their
/// class/course" filters against for a student.
/// </summary>
public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public User Student { get; set; } = null!;

    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
