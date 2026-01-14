namespace UMS.Application.Contracts.Admin;

public class CreateCourseClassRequest
{
    public string CourseName { get; set; } = string.Empty;
    public string MajorName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Days { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
}
