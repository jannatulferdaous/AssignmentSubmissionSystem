using AssignmentSubmissionSystem.Application.DTOs.Assignments;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Route("api/assignments")]
[Authorize]
public class AssignmentsController : BaseApiController
{
    private readonly AppDbContext _db;

    public AssignmentsController(AppDbContext db) => _db = db;

    /// <summary>
    /// Role-scoped list:
    /// - Admin: every assignment.
    /// - Teacher: only assignments they created.
    /// - Student: only Published assignments belonging to a class they're enrolled in.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<AssignmentResponse>>> GetAll()
    {
        var query = _db.Assignments
            .Include(a => a.Subject).ThenInclude(s => s.Class)
            .Include(a => a.Teacher)
            .AsQueryable();

        query = CurrentUserRole switch
        {
            "Admin" => query,
            "Teacher" => query.Where(a => a.TeacherId == CurrentUserId),
            "Student" => query.Where(a =>
                a.Status == AssignmentStatus.Published &&
                _db.Enrollments.Any(e => e.StudentId == CurrentUserId && e.ClassId == a.Subject.ClassId)),
            _ => query.Where(a => false)
        };

        var result = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => ToResponse(a))
            .ToListAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssignmentResponse>> GetById(int id)
    {
        var assignment = await _db.Assignments
            .Include(a => a.Subject).ThenInclude(s => s.Class)
            .Include(a => a.Teacher)
            .SingleOrDefaultAsync(a => a.Id == id);

        if (assignment is null) return NotFound();

        if (!await CanView(assignment)) return Forbid();

        return Ok(ToResponse(assignment));
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<AssignmentResponse>> Create(CreateAssignmentRequest request)
    {
        if (request.MaxMarks <= 0)
        {
            return BadRequest(new { message = "MaxMarks must be greater than zero." });
        }

        // Business rule: a teacher may only create an assignment for a subject
        // they are actually assigned to teach — checked server-side, not just
        // inferred from the frontend showing them a dropdown.
        var isAssignedToSubject = await _db.TeacherAssignments
            .AnyAsync(t => t.TeacherId == CurrentUserId && t.SubjectId == request.SubjectId);
        if (!isAssignedToSubject)
        {
            return Forbid();
        }

        var assignment = new Assignment
        {
            Title = request.Title,
            Description = request.Description,
            Deadline = request.Deadline,
            MaxMarks = request.MaxMarks,
            SubjectId = request.SubjectId,
            TeacherId = CurrentUserId,
            Status = request.PublishImmediately ? AssignmentStatus.Published : AssignmentStatus.Draft
        };

        _db.Assignments.Add(assignment);
        await _db.SaveChangesAsync();

        await _db.Entry(assignment).Reference(a => a.Subject).LoadAsync();
        await _db.Entry(assignment.Subject).Reference(s => s.Class).LoadAsync();
        await _db.Entry(assignment).Reference(a => a.Teacher).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = assignment.Id }, ToResponse(assignment));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<AssignmentResponse>> Update(int id, UpdateAssignmentRequest request)
    {
        var assignment = await _db.Assignments
            .Include(a => a.Subject).ThenInclude(s => s.Class)
            .Include(a => a.Teacher)
            .SingleOrDefaultAsync(a => a.Id == id);

        if (assignment is null) return NotFound();
        if (assignment.TeacherId != CurrentUserId) return Forbid(); // owner only

        if (request.MaxMarks <= 0)
        {
            return BadRequest(new { message = "MaxMarks must be greater than zero." });
        }

        assignment.Title = request.Title;
        assignment.Description = request.Description;
        assignment.Deadline = request.Deadline;
        assignment.MaxMarks = request.MaxMarks;
        assignment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(ToResponse(assignment));
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<AssignmentResponse>> SetStatus(int id, SetAssignmentStatusRequest request)
    {
        if (!Enum.TryParse<AssignmentStatus>(request.Status, ignoreCase: true, out var parsedStatus))
        {
            return BadRequest(new { message = "status must be 'Draft' or 'Published'." });
        }

        var assignment = await _db.Assignments
            .Include(a => a.Subject).ThenInclude(s => s.Class)
            .Include(a => a.Teacher)
            .SingleOrDefaultAsync(a => a.Id == id);

        if (assignment is null) return NotFound();
        if (assignment.TeacherId != CurrentUserId) return Forbid();

        assignment.Status = parsedStatus;
        assignment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ToResponse(assignment));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id)
    {
        var assignment = await _db.Assignments.SingleOrDefaultAsync(a => a.Id == id);
        if (assignment is null) return NotFound();
        if (assignment.TeacherId != CurrentUserId) return Forbid();

        _db.Assignments.Remove(assignment); // cascades to Submissions, see SubmissionConfiguration
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> CanView(Assignment assignment)
    {
        return CurrentUserRole switch
        {
            "Admin" => true,
            "Teacher" => assignment.TeacherId == CurrentUserId,
            "Student" => assignment.Status == AssignmentStatus.Published &&
                await _db.Enrollments.AnyAsync(e => e.StudentId == CurrentUserId && e.ClassId == assignment.Subject.ClassId),
            _ => false
        };
    }

    private static AssignmentResponse ToResponse(Assignment a) => new(
        a.Id, a.Title, a.Description, a.Deadline, a.MaxMarks, a.Status.ToString(),
        a.SubjectId, a.Subject.Name, a.Subject.ClassId, a.Subject.Class.Name,
        a.TeacherId, a.Teacher.FullName, a.CreatedAt
    );
}
