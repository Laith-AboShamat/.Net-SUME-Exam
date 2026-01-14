using System.Linq;
using UMS.Application.Common.Utilities;
using UMS.Domain.Entities;
using UMS.Infrastructure.Persistence;

namespace UMS.Infrastructure.Persistence.Seeds;

public static class UniversityDbContextSeeder
{
    public static async Task SeedAsync(UniversityDbContext context)
    {
        if (context.Students.Any())
        {
            return;
        }

        var csCourse = new Course
        {
            Id = Guid.NewGuid(),
            Name = "Introduction to Programming",
            Major = "Computer Science"
        };

        var csCourseClassNormalizedDays = ScheduleHelper.NormalizeDays("Sunday, Tuesday, Thursday");
        var csCourseClass = new CourseClass
        {
            Id = Guid.NewGuid(),
            Course = csCourse,
            CourseId = csCourse.Id,
            ClassName = "CS101-A",
            Days = csCourseClassNormalizedDays,
            NormalizedDays = csCourseClassNormalizedDays,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(11, 30, 0),
            RoomNumber = "Room 101",
            Capacity = 30
        };

        var csCourseClass2NormalizedDays = ScheduleHelper.NormalizeDays("Monday, Wednesday");
        var csCourseClass2 = new CourseClass
        {
            Id = Guid.NewGuid(),
            Course = csCourse,
            CourseId = csCourse.Id,
            ClassName = "CS101-B",
            Days = csCourseClass2NormalizedDays,
            NormalizedDays = csCourseClass2NormalizedDays,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(10, 30, 0),
            RoomNumber = "Room 102",
            Capacity = 25
        };

        var seCourse = new Course
        {
            Id = Guid.NewGuid(),
            Name = "Software Engineering Principles",
            Major = "Software Engineering"
        };

        var seCourseClassNormalizedDays = ScheduleHelper.NormalizeDays("Sunday, Tuesday");
        var seCourseClass = new CourseClass
        {
            Id = Guid.NewGuid(),
            Course = seCourse,
            CourseId = seCourse.Id,
            ClassName = "SE201-A",
            Days = seCourseClassNormalizedDays,
            NormalizedDays = seCourseClassNormalizedDays,
            StartTime = new TimeSpan(12, 0, 0),
            EndTime = new TimeSpan(13, 30, 0),
            RoomNumber = "Room 201",
            Capacity = 40
        };

        var student1 = new Student
        {
            Id = Guid.NewGuid(),
            StudentNumber = "S1001",
            FullName = "Lina Haddad",
            Major = "Computer Science"
        };

        var student2 = new Student
        {
            Id = Guid.NewGuid(),
            StudentNumber = "S1002",
            FullName = "Karim Mansour",
            Major = "Computer Science"
        };

        var student3 = new Student
        {
            Id = Guid.NewGuid(),
            StudentNumber = "S2001",
            FullName = "Sara Al-Fayed",
            Major = "Software Engineering"
        };

        context.Courses.AddRange(csCourse, seCourse);
        context.CourseClasses.AddRange(csCourseClass, csCourseClass2, seCourseClass);
        context.Students.AddRange(student1, student2, student3);

        await context.SaveChangesAsync();
    }
}
