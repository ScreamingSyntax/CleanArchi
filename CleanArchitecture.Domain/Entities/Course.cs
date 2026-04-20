using System.ComponentModel.DataAnnotations;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Domain.Entities;

public class Course
{
    [Key]
    public int CourseId { get; set; }

    [Required]
    [MaxLength(200)]
    public string CourseName { get; set; } = string.Empty;

    [Required]
    public int Credits { get; set; }

    public CourseLevel Level { get; set; } = CourseLevel.Beginner;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public string? InstructorId { get; set; }
    public ApplicationUser? Instructor { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = [];
}
