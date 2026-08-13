namespace AssignmentSubmissionSystem.Domain.Enums;

/// <summary>
/// Submitted: student has submitted, not yet reviewed.
/// UnderReview: teacher has opened it but not finished grading.
/// Graded: marks and feedback have been recorded.
/// A teacher may move a submission between these states manually
/// (e.g. reopening a Graded submission back to UnderReview).
/// </summary>
public enum SubmissionStatus
{
    Submitted,
    UnderReview,
    Graded
}
