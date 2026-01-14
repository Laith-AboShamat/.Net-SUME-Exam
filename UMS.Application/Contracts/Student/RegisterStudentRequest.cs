namespace UMS.Application.Contracts.Student;

public class RegisterStudentRequest
{
    public string StudentNumber { get; set; } = string.Empty;
    public Guid CourseClassId { get; set; }
}
