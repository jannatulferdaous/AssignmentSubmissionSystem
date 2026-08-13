namespace AssignmentSubmissionSystem.Domain.Enums;

/// <summary>
/// A Draft assignment is only visible to the teacher who created it.
/// A Published assignment becomes visible to students enrolled in its class.
/// </summary>
public enum AssignmentStatus
{
    Draft,
    Published
}
