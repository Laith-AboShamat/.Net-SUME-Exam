using UMS.Application.Contracts.Student;

namespace UMS.Application.Services.Student;

public interface IStudentPortalService
{
    Task<IReadOnlyCollection<AvailableCourseClassResponse>> GetOpenClassesForStudentAsync(string studentNumber, CancellationToken cancellationToken);
    Task<StudentEnrollmentResponse> RegisterStudentForClassAsync(RegisterStudentRequest request, CancellationToken cancellationToken);
}
