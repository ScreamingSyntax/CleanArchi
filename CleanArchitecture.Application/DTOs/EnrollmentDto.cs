using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Application.DTOs;

public class EnrollmentDto
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public EnrollmentStatus Status { get; set; }
}

public class CreateEnrollmentDto
{
    public int CourseId { get; set; }
}

public class UpdateEnrollmentStatusDto
{
    public EnrollmentStatus Status { get; set; }
}
