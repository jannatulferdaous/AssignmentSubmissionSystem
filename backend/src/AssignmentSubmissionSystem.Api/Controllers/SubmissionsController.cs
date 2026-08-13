using AssignmentSubmissionSystem.Application.Common.Interfaces;
using AssignmentSubmissionSystem.Application.DTOs.Submissions;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Authorize]
public class SubmissionsController : BaseApiController
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".doc", ".docx", ".txt", ".jpg", ".jpeg", ".png" };
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;

    public SubmissionsController(AppDbContext db, IFileStorageService fileStorage)
    {
        _db = db;
        _fileStorage = fileStorage;
    }

    /// <summary>
    /// Student submits or updates their answer for an assignment.
    /// Creating and updating share this one endpoint (upsert), since the
    /// domain rule is "one submission per student per assignment" —
    /// see the unique index in SubmissionConfiguration.
    /// </summary>
    [HttpPost("api/assignments/{assignmentId:int}/submissions")]
    [Authorize(Roles = "Student")]
    [RequestSizeLimit(MaxFileSizeBytes)]
    public async Task<ActionResult<SubmissionResponse>> Submit(
        int assignmentId, [FromForm] string? textAnswer, IFormFile? file)
    {
        var assignment = await _db.Assignments
            .Include(a => a.Subject)
            .SingleOrDefaultAsync(a => a.Id == assignmentId);

        if (assignment is null) return NotFound(new { message = "Assignment not found." });

        if (assignment.Status != AssignmentStatus.Published)
        {
            return Forbid(); // students can't submit against a draft
        }

        var isEnrolled = await _db.Enrollments
            .AnyAsync(e => e.StudentId == CurrentUserId && e.ClassId == assignment.Subject.ClassId);
        if (!isEnrolled)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(textAnswer) && file is null)
        {
            return BadRequest(new { message = "Provide a text answer, a file, or both." });
        }

        if (file is not null)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest(new { message = $"File type '{extension}' is not allowed." });
            }
            if (file.Length > MaxFileSizeBytes)
            {
                return BadRequest(new { message = "File exceeds the 10MB limit." });
            }
        }

        var existing = await _db.Submissions
            .SingleOrDefaultAsync(s => s.AssignmentId == assignmentId && s.StudentId == CurrentUserId);

        var isUpdate = existing is not null;

        // Business rule: creating is only allowed before the deadline; updating
        // an existing submission is likewise only allowed before the deadline.
        if (DateTime.UtcNow > assignment.Deadline)
        {
            return BadRequest(new { message = "The deadline for this assignment has passed." });
        }

        string? storedFilePath = existing?.FilePath;
        string? storedFileName = existing?.FileName;

        if (file is not null)
        {
            await using var stream = file.OpenReadStream();
            var (path, name) = await _fileStorage.SaveAsync(stream, file.FileName);
            storedFilePath = path;
            storedFileName = file.FileName; // keep the original name for display; `name` (GUID-based) is the on-disk name
        }

        if (isUpdate)
        {
            existing!.TextAnswer = textAnswer ?? existing.TextAnswer;
            if (file is not null)
            {
                existing.FilePath = storedFilePath;
                existing.FileName = storedFileName;
            }
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            existing = new Submission
            {
                AssignmentId = assignmentId,
                StudentId = CurrentUserId,
                TextAnswer = textAnswer,
                FilePath = storedFilePath,
                FileName = storedFileName,
                Status = SubmissionStatus.Submitted
            };
            _db.Submissions.Add(existing);
        }

        await _db.SaveChangesAsync();

        var student = await _db.Users.FindAsync(CurrentUserId);
        return Ok(ToResponse(existing, assignment.Title, student!.FullName, assignment.MaxMarks));
    }

    /// <summary>Teacher: lists every submission for an assignment they own.</summary>
    [HttpGet("api/assignments/{assignmentId:int}/submissions")]
    [Authorize(Roles = "Teacher,Admin")]
    public async Task<ActionResult<List<SubmissionResponse>>> GetForAssignment(int assignmentId)
    {
        var assignment = await _db.Assignments.SingleOrDefaultAsync(a => a.Id == assignmentId);
        if (assignment is null) return NotFound();

        if (CurrentUserRole == "Teacher" && assignment.TeacherId != CurrentUserId)
        {
            return Forbid();
        }

        var submissions = await _db.Submissions
            .Include(s => s.Student)
            .Where(s => s.AssignmentId == assignmentId)
            .OrderBy(s => s.Student.FullName)
            .ToListAsync();

        return Ok(submissions.Select(s => ToResponse(s, assignment.Title, s.Student.FullName, assignment.MaxMarks)));
    }

    /// <summary>Student: view their own submission for one assignment.</summary>
    [HttpGet("api/assignments/{assignmentId:int}/submissions/mine")]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<SubmissionResponse>> GetMine(int assignmentId)
    {
        var submission = await _db.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .SingleOrDefaultAsync(s => s.AssignmentId == assignmentId && s.StudentId == CurrentUserId);

        if (submission is null) return NotFound();

        return Ok(ToResponse(submission, submission.Assignment.Title, submission.Student.FullName, submission.Assignment.MaxMarks));
    }

    [HttpGet("api/submissions/{id:int}/file")]
    public async Task<IActionResult> DownloadFile(int id)
    {
        var submission = await _db.Submissions
            .Include(s => s.Assignment)
            .SingleOrDefaultAsync(s => s.Id == id);

        if (submission is null || submission.FilePath is null) return NotFound();

        var canAccess = CurrentUserRole switch
        {
            "Admin" => true,
            "Teacher" => submission.Assignment.TeacherId == CurrentUserId,
            "Student" => submission.StudentId == CurrentUserId,
            _ => false
        };
        if (!canAccess) return Forbid();

        var stream = await _fileStorage.OpenReadAsync(submission.FilePath);
        return File(stream, "application/octet-stream", submission.FileName ?? "submission");
    }

    /// <summary>Teacher: records marks/feedback and updates status.</summary>
    [HttpPut("api/submissions/{id:int}/grade")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<SubmissionResponse>> Grade(int id, GradeSubmissionRequest request)
    {
        var submission = await _db.Submissions
            .Include(s => s.Assignment)
            .Include(s => s.Student)
            .SingleOrDefaultAsync(s => s.Id == id);

        if (submission is null) return NotFound();
        if (submission.Assignment.TeacherId != CurrentUserId) return Forbid();

        if (!Enum.TryParse<SubmissionStatus>(request.Status, ignoreCase: true, out var status))
        {
            return BadRequest(new { message = "status must be Submitted, UnderReview, or Graded." });
        }

        // Business rule: marks can't be negative or exceed the assignment's MaxMarks.
        if (request.Marks < 0 || request.Marks > submission.Assignment.MaxMarks)
        {
            return BadRequest(new { message = $"Marks must be between 0 and {submission.Assignment.MaxMarks}." });
        }

        submission.Marks = request.Marks;
        submission.Feedback = request.Feedback;
        submission.Status = status;
        submission.GradedByTeacherId = CurrentUserId;
        submission.GradedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(ToResponse(submission, submission.Assignment.Title, submission.Student.FullName, submission.Assignment.MaxMarks));
    }

    private static SubmissionResponse ToResponse(Submission s, string assignmentTitle, string studentName, int maxMarks) => new(
        s.Id, s.AssignmentId, assignmentTitle, s.StudentId, studentName,
        s.TextAnswer, s.FileName, s.FilePath is not null,
        s.Status.ToString(), s.Marks, maxMarks, s.Feedback,
        s.SubmittedAt, s.UpdatedAt, s.GradedAt
    );
}
