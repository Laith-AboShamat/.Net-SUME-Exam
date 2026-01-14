namespace UMS.Domain.Entities;

public class CourseClass
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string ClassName { get; set; } = null!;
    public string Days { get; set; } = null!;
    public string NormalizedDays { get; set; } = null!;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int Capacity { get; set; }

    public Course Course { get; set; } = null!;
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
