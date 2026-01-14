using UMS.Application.Contracts.Admin;

namespace UMS.Application.Services.Admin;

public interface ICourseAdminService
{
    Task<CourseClassResponse> CreateCourseClassAsync(CreateCourseClassRequest request, CancellationToken cancellationToken);
}
