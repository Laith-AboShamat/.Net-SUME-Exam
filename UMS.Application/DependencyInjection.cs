using Microsoft.Extensions.DependencyInjection;
using UMS.Application.Services.Admin;
using UMS.Application.Services.Student;

namespace UMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICourseAdminService, CourseAdminService>();
        services.AddScoped<IStudentPortalService, StudentPortalService>();

        return services;
    }
}
