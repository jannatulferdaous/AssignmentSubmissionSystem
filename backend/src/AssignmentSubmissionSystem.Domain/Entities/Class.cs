namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// Represents a "class" or "course" (e.g. "Class 10", "BSc CSE - 2nd Year").
/// </summary>
public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
