namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// A Subject always belongs to exactly one Class (e.g. "Mathematics" under "Class 10").
/// </summary>
public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;

    public ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
}
