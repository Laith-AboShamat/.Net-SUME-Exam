using Microsoft.EntityFrameworkCore;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;
using UMS.Infrastructure.Persistence;

namespace UMS.Infrastructure.Repositories;

public class UniversityRepository : IUniversityRepository
{
    private readonly UniversityDbContext _context;

    public UniversityRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public async Task<Course?> GetCourseByNameAsync(string courseName, string majorName, CancellationToken cancellationToken)
    {
        var normalizedCourse = courseName.Trim();
        var normalizedMajor = majorName.Trim();

        return await _context.Courses
            .Include(c => c.Classes)
            .FirstOrDefaultAsync(c => c.Name == normalizedCourse && c.Major == normalizedMajor, cancellationToken);
    }

    public async Task AddCourseAsync(Course course, CancellationToken cancellationToken)
    {
        await _context.Courses.AddAsync(course, cancellationToken);
    }

    public async Task<bool> ClassScheduleExistsAsync(string normalizedDays, TimeSpan startTime, TimeSpan endTime, CancellationToken cancellationToken)
    {
        var normalized = normalizedDays.Trim();

        return await _context.CourseClasses
            .AnyAsync(c => c.NormalizedDays == normalized && c.StartTime == startTime && c.EndTime == endTime, cancellationToken);
    }

    public async Task AddCourseClassAsync(CourseClass courseClass, CancellationToken cancellationToken)
    {
        await _context.CourseClasses.AddAsync(courseClass, cancellationToken);
    }

    public async Task<List<CourseClass>> GetOpenCourseClassesByMajorAsync(string majorName, CancellationToken cancellationToken)
    {
        var normalizedMajor = majorName.Trim();

        return await _context.CourseClasses
            .AsNoTracking()
            .Include(c => c.Course)
            .Include(c => c.Enrollments)
            .Where(c => c.Course.Major == normalizedMajor)
            .ToListAsync(cancellationToken);
    }

    public async Task<CourseClass?> GetCourseClassWithDetailsAsync(Guid courseClassId, CancellationToken cancellationToken)
    {
        return await _context.CourseClasses
            .Include(c => c.Course)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == courseClassId, cancellationToken);
    }

    public async Task<Student?> GetStudentWithEnrollmentsAsync(string studentNumber, CancellationToken cancellationToken)
    {
        var normalizedStudentNumber = studentNumber.Trim();

        return await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.CourseClass)
                    .ThenInclude(cc => cc.Course)
            .FirstOrDefaultAsync(s => s.StudentNumber == normalizedStudentNumber, cancellationToken);
    }

    public async Task AddEnrollmentAsync(Enrollment enrollment, CancellationToken cancellationToken)
    {
        await _context.Enrollments.AddAsync(enrollment, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
