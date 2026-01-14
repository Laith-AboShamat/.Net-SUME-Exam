using System.Collections.Generic;
using System.Linq;
using UMS.Application.Common.Exceptions;
using UMS.Application.Common.Utilities;
using UMS.Application.Contracts.Admin;
using UMS.Application.Interfaces;
using UMS.Domain.Entities;

namespace UMS.Application.Services.Admin;

public class CourseAdminService : ICourseAdminService
{
    private readonly IUniversityRepository _repository;

    public CourseAdminService(IUniversityRepository repository)
    {
        _repository = repository;
    }

    public async Task<CourseClassResponse> CreateCourseClassAsync(CreateCourseClassRequest request, CancellationToken cancellationToken)
    {
        var errors = ValidateRequest(request);
        if (errors.Count > 0)
        {
            throw new ValidationException("One or more validation errors occurred.", errors);
        }

        var normalizedDays = ScheduleHelper.NormalizeDays(request.Days);
        var startTime = TimeSpan.Parse(request.StartTime);
        var endTime = TimeSpan.Parse(request.EndTime);

        if (await _repository.ClassScheduleExistsAsync(normalizedDays, startTime, endTime, cancellationToken))
        {
            throw new ConflictException("A class with the same schedule already exists.");
        }

        var course = await _repository.GetCourseByNameAsync(request.CourseName.Trim(), request.MajorName.Trim(), cancellationToken);
        if (course is null)
        {
            course = new Course
            {
                Id = Guid.NewGuid(),
                Name = request.CourseName.Trim(),
                Major = request.MajorName.Trim()
            };

            await _repository.AddCourseAsync(course, cancellationToken);
        }

        var courseClass = new CourseClass
        {
            Id = Guid.NewGuid(),
            CourseId = course.Id,
            Course = course,
            ClassName = request.ClassName.Trim(),
            Days = normalizedDays,
            NormalizedDays = normalizedDays,
            StartTime = startTime,
            EndTime = endTime,
            RoomNumber = request.RoomNumber.Trim(),
            Capacity = request.Capacity
        };

        await _repository.AddCourseClassAsync(courseClass, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new CourseClassResponse
        {
            Id = courseClass.Id,
            CourseName = course.Name,
            MajorName = course.Major,
            ClassName = courseClass.ClassName,
            Days = courseClass.Days,
            StartTime = ScheduleHelper.FormatTime(courseClass.StartTime),
            EndTime = ScheduleHelper.FormatTime(courseClass.EndTime),
            RoomNumber = courseClass.RoomNumber,
            Capacity = courseClass.Capacity,
            SeatsTaken = 0
        };
    }

    private static Dictionary<string, string[]> ValidateRequest(CreateCourseClassRequest request)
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

        if (string.IsNullOrWhiteSpace(request.CourseName))
        {
            AddError(nameof(request.CourseName), "Course name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.MajorName))
        {
            AddError(nameof(request.MajorName), "Major name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.ClassName))
        {
            AddError(nameof(request.ClassName), "Class name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Days))
        {
            AddError(nameof(request.Days), "Days are required.");
        }

        if (string.IsNullOrWhiteSpace(request.StartTime) || !TimeSpan.TryParse(request.StartTime, out _))
        {
            AddError(nameof(request.StartTime), "Start time must be a valid HH:mm value.");
        }

        if (string.IsNullOrWhiteSpace(request.EndTime) || !TimeSpan.TryParse(request.EndTime, out _))
        {
            AddError(nameof(request.EndTime), "End time must be a valid HH:mm value.");
        }

        if (TimeSpan.TryParse(request.StartTime, out var startTime) && TimeSpan.TryParse(request.EndTime, out var endTime))
        {
            if (startTime >= endTime)
            {
                AddError(nameof(request.EndTime), "End time must be after start time.");
            }
        }

        if (string.IsNullOrWhiteSpace(request.RoomNumber))
        {
            AddError(nameof(request.RoomNumber), "Room number is required.");
        }

        if (request.Capacity <= 0)
        {
            AddError(nameof(request.Capacity), "Capacity must be a positive number.");
        }

        return errors;
    }
}
