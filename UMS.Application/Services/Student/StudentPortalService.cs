using System.Collections.Generic;
using System.Linq;
using UMS.Application.Common.Exceptions;
using UMS.Application.Common.Utilities;
using UMS.Application.Contracts.Student;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services.Student;

public class StudentPortalService : IStudentPortalService
{
    private readonly IUniversityRepository _repository;

    public StudentPortalService(IUniversityRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<AvailableCourseClassResponse>> GetOpenClassesForStudentAsync(string studentNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(studentNumber))
        {
            throw new ValidationException("Student number is required.");
        }

        var student = await _repository.GetStudentWithEnrollmentsAsync(studentNumber.Trim(), cancellationToken);
        if (student is null)
        {
            throw new NotFoundException("Student not found.");
        }

        var classes = await _repository.GetOpenCourseClassesByMajorAsync(student.Major, cancellationToken);

        return classes
            .Where(c => c.Enrollments.Count < c.Capacity)
            .Where(c => student.Enrollments.All(e => e.CourseClassId != c.Id))
            .Select(c => new AvailableCourseClassResponse
            {
                ClassId = c.Id,
                CourseName = c.Course.Name,
                ClassName = c.ClassName,
                Days = c.Days,
                StartTime = ScheduleHelper.FormatTime(c.StartTime),
                EndTime = ScheduleHelper.FormatTime(c.EndTime),
                RoomNumber = c.RoomNumber,
                Capacity = c.Capacity,
                SeatsTaken = c.Enrollments.Count
            })
            .OrderBy(c => c.CourseName)
            .ThenBy(c => c.StartTime)
            .ToArray();
    }

    public async Task<StudentEnrollmentResponse> RegisterStudentForClassAsync(RegisterStudentRequest request, CancellationToken cancellationToken)
    {
        var errors = ValidateRegisterRequest(request);
        if (errors.Count > 0)
        {
            throw new ValidationException("One or more validation errors occurred.", errors);
        }

        var student = await _repository.GetStudentWithEnrollmentsAsync(request.StudentNumber.Trim(), cancellationToken);
        if (student is null)
        {
            throw new NotFoundException("Student not found.");
        }

        var courseClass = await _repository.GetCourseClassWithDetailsAsync(request.CourseClassId, cancellationToken);
        if (courseClass is null)
        {
            throw new NotFoundException("Course class not found.");
        }

        if (!string.Equals(student.Major, courseClass.Course.Major, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("Student major does not match the course class major.");
        }

        if (courseClass.Enrollments.Count >= courseClass.Capacity)
        {
            throw new ConflictException("The course class has reached its capacity.");
        }

        if (student.Enrollments.Any(e => e.CourseClassId == courseClass.Id))
        {
            throw new ConflictException("Student is already registered in this class.");
        }

        EnsureNoScheduleConflict(student.Enrollments, courseClass);

        var enrollment = new Enrollment
        {
            Id = Guid.NewGuid(),
            CourseClassId = courseClass.Id,
            StudentId = student.Id,
            RegisteredAtUtc = DateTime.UtcNow
        };

        await _repository.AddEnrollmentAsync(enrollment, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new StudentEnrollmentResponse
        {
            EnrollmentId = enrollment.Id,
            CourseClassId = courseClass.Id,
            CourseName = courseClass.Course.Name,
            ClassName = courseClass.ClassName,
            StudentNumber = student.StudentNumber,
            StudentName = student.FullName,
            StudentMajor = student.Major,
            RegisteredAtUtc = enrollment.RegisteredAtUtc
        };
    }

    private static Dictionary<string, string[]> ValidateRegisterRequest(RegisterStudentRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        void AddError(string key, string message)
        {
            if (errors.TryGetValue(key, out var existing))
            {
                var combined = existing.ToList();
                combined.Add(message);
                errors[key] = combined.ToArray();
            }
            else
            {
                errors[key] = new[] { message };
            }
        }

        if (string.IsNullOrWhiteSpace(request.StudentNumber))
        {
            AddError(nameof(request.StudentNumber), "Student number is required.");
        }

        if (request.CourseClassId == Guid.Empty)
        {
            AddError(nameof(request.CourseClassId), "Course class id is required.");
        }

        return errors;
    }

    private static void EnsureNoScheduleConflict(IEnumerable<Enrollment> studentEnrollments, CourseClass targetClass)
    {
        var targetDays = ScheduleHelper.ParseDays(targetClass.NormalizedDays);

        foreach (var enrollment in studentEnrollments)
        {
            var existingClass = enrollment.CourseClass;
            if (existingClass is null)
            {
                continue;
            }

            var existingDays = ScheduleHelper.ParseDays(existingClass.NormalizedDays);
            var sharesDay = ScheduleHelper.SharesAnyDay(existingDays, targetDays);
            var overlaps = ScheduleHelper.HasTimeOverlap(existingClass.StartTime, existingClass.EndTime, targetClass.StartTime, targetClass.EndTime);

            if (sharesDay && overlaps)
            {
                throw new ConflictException($"Schedule conflict detected with class '{existingClass.ClassName}'.");
            }
        }
    }
}
