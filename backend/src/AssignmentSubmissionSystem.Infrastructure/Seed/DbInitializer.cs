using AssignmentSubmissionSystem.Application.Common.Interfaces;
using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissionSystem.Infrastructure.Seed;

/// <summary>
/// Seeds demo data so the reviewer can log in immediately with the credentials
/// listed in the README, without manually creating any records.
/// Passwords here are intentionally simple — this is seed data for a
/// take-home evaluation, not a production system. See README "Demo credentials".
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
        {
            return; // already seeded
        }

        var admin = new User
        {
            FullName = "System Admin",
            Email = "admin@demo.com",
            PasswordHash = passwordHasher.Hash("Admin@123"),
            Role = UserRole.Admin
        };

        var teacher = new User
        {
            FullName = "Rahim Uddin",
            Email = "teacher@demo.com",
            PasswordHash = passwordHasher.Hash("Teacher@123"),
            Role = UserRole.Teacher
        };

        var student = new User
        {
            FullName = "Karim Ahmed",
            Email = "student@demo.com",
            PasswordHash = passwordHasher.Hash("Student@123"),
            Role = UserRole.Student
        };

        context.Users.AddRange(admin, teacher, student);
        await context.SaveChangesAsync();

        var classA = new Class { Name = "Class 10" };
        var classB = new Class { Name = "Class 9" };
        context.Classes.AddRange(classA, classB);
        await context.SaveChangesAsync();

        var math = new Subject { Name = "Mathematics", ClassId = classA.Id };
        var science = new Subject { Name = "Science", ClassId = classA.Id };
        context.Subjects.AddRange(math, science);
        await context.SaveChangesAsync();

        context.TeacherAssignments.Add(new TeacherAssignment { TeacherId = teacher.Id, SubjectId = math.Id });
        context.TeacherAssignments.Add(new TeacherAssignment { TeacherId = teacher.Id, SubjectId = science.Id });

        // Student is enrolled in Class 10 only, demonstrating the many-to-many
        // model (they could be added to classB too, via a second Enrollment row).
        context.Enrollments.Add(new Enrollment { StudentId = student.Id, ClassId = classA.Id });

        await context.SaveChangesAsync();

        context.Assignments.AddRange(
            new Assignment
            {
                Title = "Algebra Basics",
                Description = "Solve the attached set of linear equations and show your work.",
                Deadline = DateTime.UtcNow.AddDays(7),
                MaxMarks = 100,
                Status = AssignmentStatus.Published,
                SubjectId = math.Id,
                TeacherId = teacher.Id
            },
            new Assignment
            {
                Title = "Photosynthesis Essay (Draft)",
                Description = "Write a short essay on the stages of photosynthesis.",
                Deadline = DateTime.UtcNow.AddDays(10),
                MaxMarks = 50,
                Status = AssignmentStatus.Draft,
                SubjectId = science.Id,
                TeacherId = teacher.Id
            }
        );

        await context.SaveChangesAsync();
    }
}
