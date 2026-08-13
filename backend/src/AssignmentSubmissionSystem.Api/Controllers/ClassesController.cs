using AssignmentSubmissionSystem.Application.DTOs.Classes;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Api.Controllers;

[ApiController]
[Route("api/classes")]
[Authorize] // any authenticated role may read; only Admin may write (enforced per-action below)
public class ClassesController : BaseApiController
{
    private readonly AppDbContext _db;

    public ClassesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<ClassResponse>>> GetAll()
    {
        var classes = await _db.Classes
            .OrderBy(c => c.Name)
            .Select(c => new ClassResponse(c.Id, c.Name))
            .ToListAsync();

        return Ok(classes);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ClassResponse>> Create(CreateClassRequest request)
    {
        var entity = new Class { Name = request.Name };
        _db.Classes.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new ClassResponse(entity.Id, entity.Name));
    }
}
