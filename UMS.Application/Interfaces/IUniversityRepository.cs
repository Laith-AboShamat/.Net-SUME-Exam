using UMS.Domain.Entities;

namespace UMS.Application.Interfaces;

public interface IUniversityRepository
{
    Task<Course?> GetCourseByNameAsync(string courseName, string majorName, CancellationToken cancellationToken);
    Task AddCourseAsync(Course course, CancellationToken cancellationToken);
    Task<bool> ClassScheduleExistsAsync(string normalizedDays, TimeSpan startTime, TimeSpan endTime, CancellationToken cancellationToken);
    Task AddCourseClassAsync(CourseClass courseClass, CancellationToken cancellationToken);
    Task<List<CourseClass>> GetOpenCourseClassesByMajorAsync(string majorName, CancellationToken cancellationToken);
    Task<CourseClass?> GetCourseClassWithDetailsAsync(Guid courseClassId, CancellationToken cancellationToken);
    Task<Student?> GetStudentWithEnrollmentsAsync(string studentNumber, CancellationToken cancellationToken);
    Task AddEnrollmentAsync(Enrollment enrollment, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
