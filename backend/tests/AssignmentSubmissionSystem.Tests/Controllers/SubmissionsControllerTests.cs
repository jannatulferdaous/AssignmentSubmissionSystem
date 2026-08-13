using AssignmentSubmissionSystem.Api.Controllers;
using AssignmentSubmissionSystem.Application.Common.Interfaces;
using AssignmentSubmissionSystem.Application.DTOs.Submissions;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Tests.TestHelpers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AssignmentSubmissionSystem.Tests.Controllers;

public class SubmissionsControllerTests
{
    private static SubmissionsController BuildController(
        AssignmentSubmissionSystem.Infrastructure.Persistence.AppDbContext db,
        Mock<IFileStorageService>? fileStorageMock = null)
    {
        var storage = fileStorageMock?.Object ?? Mock.Of<IFileStorageService>();
        return new SubmissionsController(db, storage);
    }

    private static Assignment SeedPublishedAssignment(
        AssignmentSubmissionSystem.Infrastructure.Persistence.AppDbContext db,
        SeededGraph graph, DateTime deadline, int maxMarks = 100)
    {
        var assignment = new Assignment
        {
            Title = "Algebra", Description = "D", Deadline = deadline, MaxMarks = maxMarks,
            SubjectId = graph.Subject.Id, TeacherId = graph.Teacher.Id, Status = AssignmentStatus.Published
        };
        db.Assignments.Add(assignment);
        db.SaveChanges();
        return assignment;
    }

    [Fact]
    public async Task Submit_ReturnsBadRequest_WhenDeadlineHasPassed()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(-1)); // past deadline

        var controller = BuildController(db);
        controller.SetUser(graph.Student.Id, "Student");

        var result = await controller.Submit(assignment.Id, "My answer", null);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Submit_ReturnsForbid_WhenStudentNotEnrolledInClass()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3));

        var controller = BuildController(db);
        controller.SetUser(graph.UnenrolledStudent.Id, "Student");

        var result = await controller.Submit(assignment.Id, "My answer", null);

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Submit_ReturnsBadRequest_WhenNeitherTextNorFileProvided()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3));

        var controller = BuildController(db);
        controller.SetUser(graph.Student.Id, "Student");

        var result = await controller.Submit(assignment.Id, null, null);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Submit_CreatesNewSubmission_OnFirstCall()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3));

        var controller = BuildController(db);
        controller.SetUser(graph.Student.Id, "Student");

        var result = await controller.Submit(assignment.Id, "First attempt", null);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<SubmissionResponse>(ok.Value);

        Assert.Equal("First attempt", response.TextAnswer);
        Assert.Single(db.Submissions);
    }

    [Fact]
    public async Task Submit_UpdatesExistingSubmission_OnSecondCall_InsteadOfCreatingANewRow()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3));

        var controller = BuildController(db);
        controller.SetUser(graph.Student.Id, "Student");

        await controller.Submit(assignment.Id, "First attempt", null);
        var secondResult = await controller.Submit(assignment.Id, "Revised answer", null);

        var ok = Assert.IsType<OkObjectResult>(secondResult.Result);
        var response = Assert.IsType<SubmissionResponse>(ok.Value);

        Assert.Equal("Revised answer", response.TextAnswer);
        Assert.Single(db.Submissions); // still exactly one row for this (assignment, student) pair
    }

    [Fact]
    public async Task Grade_ReturnsBadRequest_WhenMarksExceedMaxMarks()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3), maxMarks: 50);

        var submitController = BuildController(db);
        submitController.SetUser(graph.Student.Id, "Student");
        await submitController.Submit(assignment.Id, "Answer", null);
        var submission = db.Submissions.Single();

        var gradeController = BuildController(db);
        gradeController.SetUser(graph.Teacher.Id, "Teacher");

        var result = await gradeController.Grade(submission.Id, new GradeSubmissionRequest(75, "Good effort", "Graded"));

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Grade_ReturnsForbid_WhenCallerIsNotTheAssignmentsOwningTeacher()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3));

        var submitController = BuildController(db);
        submitController.SetUser(graph.Student.Id, "Student");
        await submitController.Submit(assignment.Id, "Answer", null);
        var submission = db.Submissions.Single();

        var gradeController = BuildController(db);
        gradeController.SetUser(graph.OtherTeacher.Id, "Teacher"); // not this assignment's teacher

        var result = await gradeController.Grade(submission.Id, new GradeSubmissionRequest(40, "Feedback", "Graded"));

        Assert.IsType<ForbidResult>(result.Result);
    }

    [Fact]
    public async Task Grade_Succeeds_AndRecordsMarksFeedbackAndStatus_WhenWithinRange()
    {
        var db = TestDbContextFactory.Create();
        var graph = SeededGraph.Build(db);
        var assignment = SeedPublishedAssignment(db, graph, DateTime.UtcNow.AddDays(3), maxMarks: 100);

        var submitController = BuildController(db);
        submitController.SetUser(graph.Student.Id, "Student");
        await submitController.Submit(assignment.Id, "Answer", null);
        var submission = db.Submissions.Single();

        var gradeController = BuildController(db);
        gradeController.SetUser(graph.Teacher.Id, "Teacher");

        var result = await gradeController.Grade(submission.Id, new GradeSubmissionRequest(88, "Well done", "Graded"));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<SubmissionResponse>(ok.Value);

        Assert.Equal(88, response.Marks);
        Assert.Equal("Well done", response.Feedback);
        Assert.Equal("Graded", response.Status);
    }
}
