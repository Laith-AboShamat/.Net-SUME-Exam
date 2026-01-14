namespace UMS.Domain.Entities;

public class Course
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Major { get; set; } = null!;

    public ICollection<CourseClass> Classes { get; set; } = new List<CourseClass>();
}
