using AssignmentSubmissionSystem.Domain.Entities;
using AssignmentSubmissionSystem.Domain.Enums;
using AssignmentSubmissionSystem.Infrastructure.Persistence;

namespace AssignmentSubmissionSystem.Tests.TestHelpers;

/// <summary>
/// Builds one consistent, minimal domain graph (one class, one subject, one
/// teacher assigned to it, one student enrolled in it) that most tests can
/// reuse instead of hand-rolling entities every time.
/// </summary>
public class SeededGraph
{
    public required Class Class { get; init; }
    public required Subject Subject { get; init; }
    public required User Teacher { get; init; }
    public required User OtherTeacher { get; init; }
    public required User Student { get; init; }
    public required User UnenrolledStudent { get; init; }

    public static SeededGraph Build(AppDbContext db)
    {
        var teacher = new User { FullName = "Teacher One", Email = "t1@test.com", PasswordHash = "x", Role = UserRole.Teacher };
        var otherTeacher = new User { FullName = "Teacher Two", Email = "t2@test.com", PasswordHash = "x", Role = UserRole.Teacher };
        var student = new User { FullName = "Student One", Email = "s1@test.com", PasswordHash = "x", Role = UserRole.Student };
        var unenrolledStudent = new User { FullName = "Student Two", Email = "s2@test.com", PasswordHash = "x", Role = UserRole.Student };

        db.Users.AddRange(teacher, otherTeacher, student, unenrolledStudent);
        db.SaveChanges();

        var cls = new Class { Name = "Class 10" };
        db.Classes.Add(cls);
        db.SaveChanges();

        var subject = new Subject { Name = "Mathematics", ClassId = cls.Id };
        db.Subjects.Add(subject);
        db.SaveChanges();

        db.TeacherAssignments.Add(new TeacherAssignment { TeacherId = teacher.Id, SubjectId = subject.Id });
        db.Enrollments.Add(new Enrollment { StudentId = student.Id, ClassId = cls.Id });
        db.SaveChanges();

        return new SeededGraph
        {
            Class = cls,
            Subject = subject,
            Teacher = teacher,
            OtherTeacher = otherTeacher,
            Student = student,
            UnenrolledStudent = unenrolledStudent
        };
    }
}
