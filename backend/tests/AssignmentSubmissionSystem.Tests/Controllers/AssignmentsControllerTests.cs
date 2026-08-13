using AssignmentSubmissionSystem.Api.Controllers;
using AssignmentSubmissionSystem.Application.DTOs.Assignments;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AssignmentSubmissionSystem.Tests.Controllers;

public class AssignmentsControllerTests
{
    [Fact]
    public async Task Create_ReturnsForbid_WhenTeacherNotAssignedToSubject()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var controller = new AssignmentsController(db);
        controller.SetUser(graph.OtherTeacher.Id, "Teacher"); // not assigned to graph.Subject

        var request = new CreateAssignmentRequest("Title", "Desc", DateTime.UtcNow.AddDays(3), 100, graph.Subject.Id, true);
        var result = await controller.Create(request);

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Create_Succeeds_WhenTeacherIsAssignedToSubject()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var controller = new AssignmentsController(db);
        controller.SetUser(graph.Teacher.Id, "Teacher");

        var request = new CreateAssignmentRequest("Algebra", "Desc", DateTime.UtcNow.AddDays(3), 100, graph.Subject.Id, true);
        var result = await controller.Create(request);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var response = Assert.IsType<AssignmentResponse>(created.Value);
        Assert.Equal("Published", response.Status);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenMaxMarksIsZeroOrNegative()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var controller = new AssignmentsController(db);
        controller.SetUser(graph.Teacher.Id, "Teacher");

        var request = new CreateAssignmentRequest("Algebra", "Desc", DateTime.UtcNow.AddDays(3), 0, graph.Subject.Id, true);
        var result = await controller.Create(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Update_ReturnsForbid_WhenCallerIsNotTheOwningTeacher()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = new Assignment
        {
            Title = "Original", Description = "D", Deadline = DateTime.UtcNow.AddDays(5),
            MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id,
            Status = AssignmentStatus.Draft
        };
        db.Assignments.Add(assignment);
        await db.SaveChangesAsync();

        var controller = new AssignmentsController(db);
        controller.SetUser(graph.OtherTeacher.Id, "Teacher"); // different teacher

        var request = new UpdateAssignmentRequest("Changed", "D2", DateTime.UtcNow.AddDays(6), 90);
        var result = await controller.Update(assignment.Id, request);

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task GetAll_ForStudent_ReturnsOnlyPublishedAssignmentsInEnrolledClasses()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);

        db.Assignments.AddRange(
            new Assignment { Title = "Published", Description = "D", Deadline = DateTime.UtcNow.AddDays(3), MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id, Status = AssignmentStatus.Published },
            new Assignment { Title = "Draft", Description = "D", Deadline = DateTime.UtcNow.AddDays(3), MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id, Status = AssignmentStatus.Draft }
        );
        await db.SaveChangesAsync();

        var controller = new AssignmentsController(db);
        controller.SetUser(graph.Student.Id, "Student");

        var result = await controller.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsType<List<AssignmentResponse>>(ok.Value);

        Assert.Single(list);
        Assert.Equal("Published", list[0].Title);
    }

    [Fact]
    public async Task GetAll_ForUnenrolledStudent_ReturnsEmptyList()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);

        db.Assignments.Add(new Assignment
        {
            Title = "Published", Description = "D", Deadline = DateTime.UtcNow.AddDays(3),
            MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id, Status = AssignmentStatus.Published
        });
        await db.SaveChangesAsync();

        var controller = new AssignmentsController(db);
        controller.SetUser(graph.UnenrolledStudent.Id, "Student");

        var result = await controller.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsType<List<AssignmentResponse>>(ok.Value);

        Assert.Empty(list);
    }

    [Fact]
    public async Task GetAll_ForTeacher_ReturnsOnlyTheirOwnAssignments()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);

        db.TeacherAssignments.Add(new TeacherAssignment { TeacherId = graph.OtherTeacher.Id, SubjectId = graph.Subject.Id });
        db.Assignments.AddRange(
            new Assignment { Title = "Mine", Description = "D", Deadline = DateTime.UtcNow.AddDays(3), MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id, Status = AssignmentStatus.Published },
            new Assignment { Title = "Not Mine", Description = "D", Deadline = DateTime.UtcNow.AddDays(3), MaxMarks = 100, SubjectId = graph.Subject.Id, TeacherId = graph.OtherTeacher.Id, Status = AssignmentStatus.Published }
        );
        await db.SaveChangesAsync();

        var controller = new AssignmentsController(db);
        controller.SetUser(graph.Teacher.Id, "Teacher");

        var result = await controller.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsType<List<AssignmentResponse>>(ok.Value);

        Assert.Single(list);
        Assert.Equal("Mine", list[0].Title);
    }
}
