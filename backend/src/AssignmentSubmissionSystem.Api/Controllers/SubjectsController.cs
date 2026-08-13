using AssignmentSubmissionSystem.Application.DTOs.Subjects;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Route("api/subjects")]
[Authorize]
public class SubjectsController : BaseApiController
{
    private readonly AppDbContext _db;

    public SubjectsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<SubjectResponse>>> GetAll([FromQuery] int? classId)
    {
        var query = _db.Subjects.Include(s => s.Class).AsQueryable();
        if (classId.HasValue)
        {
            query = query.Where(s => s.ClassId == classId.Value);
        }

        var subjects = await query
            .OrderBy(s => s.Name)
            .Select(s => new SubjectResponse(s.Id, s.Name, s.ClassId, s.Class.Name))
            .ToListAsync();

        return Ok(subjects);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SubjectResponse>> Create(CreateSubjectRequest request)
    {
        var classExists = await _db.Classes.AnyAsync(c => c.Id == request.ClassId);
        if (!classExists)
        {
            return BadRequest(new { message = "ClassId does not exist." });
        }

        var entity = new Subject { Name = request.Name, ClassId = request.ClassId };
        _db.Subjects.Add(entity);
        await _db.SaveChangesAsync();

        var className = (await _db.Classes.FindAsync(request.ClassId))!.Name;
        return CreatedAtAction(nameof(GetAll),
            new SubjectResponse(entity.Id, entity.Name, entity.ClassId, className));
    }
}
