using AssignmentSubmissionSystem.Api.Controllers;
using AssignmentSubmissionSystem.Application.DTOs.Enrollments;
using AssignmentSubmissionSystem.Application.DTOs.TeacherAssignments;
using AssignmentSubmissionSystem.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AssignmentSubmissionSystem.Tests.Controllers;

public class EnrollmentAndTeacherAssignmentTests
{
    [Fact]
    public async Task Enrollment_ReturnsConflict_WhenStudentAlreadyEnrolledInSameClass()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db); // graph.Student is already enrolled in graph.Class

        var controller = new EnrollmentsController(db);
        controller.SetUser(1, "Admin");

        var result = await controller.Create(new CreateEnrollmentRequest(graph.Student.Id, graph.Class.Id));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task TeacherAssignment_ReturnsConflict_WhenTeacherAlreadyAssignedToSameSubject()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db); // graph.Teacher is already assigned to graph.Subject

        var controller = new TeacherAssignmentsController(db);
        controller.SetUser(1, "Admin");

        var result = await controller.Create(new CreateTeacherAssignmentRequest(graph.Teacher.Id, graph.Subject.Id));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task TeacherAssignment_GetAll_ScopesTeacherToTheirOwnAssignments_EvenIfTheyPassAnotherTeacherId()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db); // graph.Teacher -> graph.Subject only
        db.TeacherAssignments.Add(new AssignmentSubmissionSystem.Domain.Entities.TeacherAssignment
        {
            TeacherId = graph.OtherTeacher.Id,
            SubjectId = graph.Subject.Id
        });
        await db.SaveChangesAsync();

        var controller = new TeacherAssignmentsController(db);
        controller.SetUser(graph.Teacher.Id, "Teacher");

        // Deliberately passing the OTHER teacher's id — the controller must ignore
        // this and scope to the caller's own id, not trust a client-supplied filter.
        var result = await controller.GetAll(teacherId: graph.OtherTeacher.Id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsType<List<TeacherAssignmentResponse>>(ok.Value);

        Assert.Single(list);
        Assert.Equal(graph.Teacher.Id, list[0].TeacherId);
    }
}
