namespace UMS.Domain.Entities;

public class Enrollment
{
    public Guid Id { get; set; }
    public Guid CourseClassId { get; set; }
    public Guid StudentId { get; set; }
    public DateTime RegisteredAtUtc { get; set; }

    public CourseClass CourseClass { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
