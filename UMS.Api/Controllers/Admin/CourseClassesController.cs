using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Application.Contracts.Admin;
using UMS.Application.Services.Admin;

namespace UMS.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/course-classes")]
[Authorize(Roles = "Admin")]
public class CourseClassesController : ControllerBase
{
    private readonly ICourseAdminService _courseAdminService;

    public CourseClassesController(ICourseAdminService courseAdminService)
    {
        _courseAdminService = courseAdminService;
    }

    [HttpPost]
    public async Task<ActionResult<CourseClassResponse>> CreateCourseClass([FromBody] CreateCourseClassRequest request, CancellationToken cancellationToken)
    {
        var result = await _courseAdminService.CreateCourseClassAsync(request, cancellationToken);
        return Created($"/api/admin/course-classes/{result.Id}", result);
    }
}
