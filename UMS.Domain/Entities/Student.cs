namespace UMS.Domain.Entities;

public class Student
{
    public Guid Id { get; set; }
    public string StudentNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Major { get; set; } = null!;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
