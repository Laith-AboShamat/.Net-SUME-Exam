using Microsoft.EntityFrameworkCore;
using UMS.Domain.Entities;

namespace UMS.Infrastructure.Persistence;

public class UniversityDbContext : DbContext
{
    public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<CourseClass> CourseClasses => Set<CourseClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.StudentNumber).IsUnique();
            entity.Property(e => e.StudentNumber)
                .HasMaxLength(32)
                .IsRequired();
            entity.Property(e => e.FullName)
                .HasMaxLength(128)
                .IsRequired();
            entity.Property(e => e.Major)
                .HasMaxLength(64)
                .IsRequired();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .IsRequired();
            entity.Property(e => e.Major)
                .HasMaxLength(64)
                .IsRequired();
            entity.HasIndex(e => new { e.Name, e.Major }).IsUnique();
        });

        modelBuilder.Entity<CourseClass>(entity =>
        {
            entity.Property(e => e.ClassName)
                .HasMaxLength(64)
                .IsRequired();
            entity.Property(e => e.Days)
                .HasMaxLength(128)
                .IsRequired();
            entity.Property(e => e.NormalizedDays)
                .HasMaxLength(128)
                .IsRequired();
            entity.Property(e => e.RoomNumber)
                .HasMaxLength(32)
                .IsRequired();
            entity.Property(e => e.Capacity)
                .IsRequired();

            entity.HasIndex(e => new { e.NormalizedDays, e.StartTime, e.EndTime })
                .IsUnique();

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Classes)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasIndex(e => new { e.StudentId, e.CourseClassId }).IsUnique();
            entity.Property(e => e.RegisteredAtUtc)
                .IsRequired();

            entity.HasOne(e => e.CourseClass)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseClassId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
