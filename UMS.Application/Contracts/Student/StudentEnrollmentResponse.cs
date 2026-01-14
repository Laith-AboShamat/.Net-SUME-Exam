namespace UMS.Application.Contracts.Student;

public class StudentEnrollmentResponse
{
    public Guid EnrollmentId { get; init; }
    public Guid CourseClassId { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public string ClassName { get; init; } = string.Empty;
    public string StudentNumber { get; init; } = string.Empty;
    public string StudentName { get; init; } = string.Empty;
    public string StudentMajor { get; init; } = string.Empty;
    public DateTime RegisteredAtUtc { get; init; }
}
