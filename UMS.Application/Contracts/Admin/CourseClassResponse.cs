namespace UMS.Application.Contracts.Admin;

public class CourseClassResponse
{
    public Guid Id { get; init; }
    public string CourseName { get; init; } = string.Empty;
    public string MajorName { get; init; } = string.Empty;
    public string ClassName { get; init; } = string.Empty;
    public string Days { get; init; } = string.Empty;
    public string StartTime { get; init; } = string.Empty;
    public string EndTime { get; init; } = string.Empty;
    public string RoomNumber { get; init; } = string.Empty;
    public int Capacity { get; init; }
    public int SeatsTaken { get; init; }
}
