using AssignmentSubmissionSystem.Domain.Enums;

namespace AssignmentSubmissionSystem.Domain.Entities;

/// <summary>
/// One Submission per (Assignment, Student) pair — a student updates the same
/// row (TextAnswer/File) rather than creating a new submission, as long as the
/// assignment's deadline hasn't passed. Enforced with a unique index in
/// AppDbContext, and checked again in the application layer before deadline.
/// </summary>
public class Submission
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;

    public int StudentId { get; set; }
    public User Student { get; set; } = null!;

    public string? TextAnswer { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }

    public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;
    public int? Marks { get; set; }
    public string? Feedback { get; set; }

    public int? GradedByTeacherId { get; set; }
    public User? GradedByTeacher { get; set; }
    public DateTime? GradedAt { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
