using AssignmentSubmissionSystem.Application.DTOs.Enrollments;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Route("api/enrollments")]
[Authorize(Roles = "Admin")]
public class EnrollmentsController : BaseApiController
{
    private readonly AppDbContext _db;

    public EnrollmentsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<EnrollmentResponse>>> GetAll([FromQuery] int? classId, [FromQuery] int? studentId)
    {
        var query = _db.Enrollments.Include(e => e.Student).Include(e => e.Class).AsQueryable();
        if (classId.HasValue) query = query.Where(e => e.ClassId == classId.Value);
        if (studentId.HasValue) query = query.Where(e => e.StudentId == studentId.Value);

        var result = await query
            .Select(e => new EnrollmentResponse(e.Id, e.StudentId, e.Student.FullName, e.ClassId, e.Class.Name))
            .ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentResponse>> Create(CreateEnrollmentRequest request)
    {
        var student = await _db.Users.SingleOrDefaultAsync(u => u.Id == request.StudentId && u.Role == UserRole.Student);
        if (student is null)
        {
            return BadRequest(new { message = "StudentId does not refer to an existing Student account." });
        }

        var classExists = await _db.Classes.AnyAsync(c => c.Id == request.ClassId);
        if (!classExists)
        {
            return BadRequest(new { message = "ClassId does not exist." });
        }

        var alreadyEnrolled = await _db.Enrollments
            .AnyAsync(e => e.StudentId == request.StudentId && e.ClassId == request.ClassId);
        if (alreadyEnrolled)
        {
            return Conflict(new { message = "Student is already enrolled in this class." });
        }

        var entity = new Enrollment { StudentId = request.StudentId, ClassId = request.ClassId };
        _db.Enrollments.Add(entity);
        await _db.SaveChangesAsync();

        var className = (await _db.Classes.FindAsync(request.ClassId))!.Name;
        return CreatedAtAction(nameof(GetAll),
            new EnrollmentResponse(entity.Id, student.Id, student.FullName, entity.ClassId, className));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Enrollments.FindAsync(id);
        if (entity is null) return NotFound();

        _db.Enrollments.Remove(entity);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
