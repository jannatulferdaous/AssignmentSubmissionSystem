using AssignmentSubmissionSystem.Application.DTOs.TeacherAssignments;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Route("api/teacher-assignments")]
[Authorize(Roles = "Admin,Teacher")]
public class TeacherAssignmentsController : BaseApiController
{
    private readonly AppDbContext _db;

    public TeacherAssignmentsController(AppDbContext db) => _db = db;

    /// <summary>
    /// Admin may query any teacher (or all) via ?teacherId=. A Teacher is
    /// always scoped to their own assignments, regardless of what (if
    /// anything) they pass as ?teacherId= — this is what lets the frontend's
    /// "create assignment" form know which subjects a teacher may pick.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<TeacherAssignmentResponse>>> GetAll([FromQuery] int? teacherId)
    {
        var query = _db.TeacherAssignments
            .Include(t => t.Teacher)
            .Include(t => t.Subject).ThenInclude(s => s.Class)
            .AsQueryable();

        if (CurrentUserRole == "Teacher")
        {
            query = query.Where(t => t.TeacherId == CurrentUserId);
        }
        else if (teacherId.HasValue)
        {
            query = query.Where(t => t.TeacherId == teacherId.Value);
        }

        var result = await query
            .Select(t => new TeacherAssignmentResponse(
                t.Id, t.TeacherId, t.Teacher.FullName,
                t.SubjectId, t.Subject.Name, t.Subject.ClassId, t.Subject.Class.Name))
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<TeacherAssignmentResponse>> Create(CreateTeacherAssignmentRequest request)
    {
        var teacher = await _db.Users.SingleOrDefaultAsync(u => u.Id == request.TeacherId && u.Role == UserRole.Teacher);
        if (teacher is null)
        {
            return BadRequest(new { message = "TeacherId does not refer to an existing Teacher account." });
        }

        var subject = await _db.Subjects.Include(s => s.Class).SingleOrDefaultAsync(s => s.Id == request.SubjectId);
        if (subject is null)
        {
            return BadRequest(new { message = "SubjectId does not exist." });
        }

        var alreadyAssigned = await _db.TeacherAssignments
            .AnyAsync(t => t.TeacherId == request.TeacherId && t.SubjectId == request.SubjectId);
        if (alreadyAssigned)
        {
            return Conflict(new { message = "Teacher is already assigned to this subject." });
        }

        var entity = new TeacherAssignment { TeacherId = request.TeacherId, SubjectId = request.SubjectId };
        _db.TeacherAssignments.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new TeacherAssignmentResponse(
            entity.Id, teacher.Id, teacher.FullName, subject.Id, subject.Name, subject.ClassId, subject.Class.Name));
    }
}
