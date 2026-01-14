using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UMS.Application.Contracts.Student;
using UMS.Application.Services.Student;

namespace UMS.Api.Controllers.Student;

[ApiController]
[Route("api/student")]
[Authorize(Roles = "Student")]
public class CourseRegistrationsController : ControllerBase
{
    private readonly IStudentPortalService _studentPortalService;

    public CourseRegistrationsController(IStudentPortalService studentPortalService)
    {
        _studentPortalService = studentPortalService;
    }

    [HttpGet("course-classes")]
    public async Task<ActionResult<IReadOnlyCollection<AvailableCourseClassResponse>>> GetOpenCourseClasses(CancellationToken cancellationToken)
    {
        var studentNumber = GetStudentNumber();
        var classes = await _studentPortalService.GetOpenClassesForStudentAsync(studentNumber, cancellationToken);
        return Ok(classes);
    }

    [HttpPost("enrollments")]
    public async Task<ActionResult<StudentEnrollmentResponse>> RegisterForClass([FromBody] RegisterStudentRequest request, CancellationToken cancellationToken)
    {
        var studentNumber = GetStudentNumber();
        request.StudentNumber = studentNumber;

        var enrollment = await _studentPortalService.RegisterStudentForClassAsync(request, cancellationToken);
        return Ok(enrollment);
    }

    private string GetStudentNumber()
    {
        var studentNumber = User.FindFirst("student_number")?.Value ?? User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(studentNumber))
        {
            throw new InvalidOperationException("Unable to resolve student number from the authenticated user.");
        }

        return studentNumber;
    }
}
