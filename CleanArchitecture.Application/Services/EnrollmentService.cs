using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Exceptions;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Services;

public class EnrollmentService(
    IEnrollmentRepository repository,
    ICourseRepository courseRepository,
    ICurrentUserService currentUser) : IEnrollmentService
{
    public async Task<IEnumerable<EnrollmentDto>> GetAllAsync()
    {
        var enrollments = await repository.GetAllWithDetailsAsync();
        return enrollments.Select(MapToDto);
    }

    public async Task<IEnumerable<EnrollmentDto>> GetMyEnrollmentsAsync()
    {
        var userId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");
        var enrollments = await repository.GetByStudentIdAsync(userId);
        return enrollments.Select(MapToDto);
    }

    public async Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId)
    {
        var course = await courseRepository.GetByIdAsync(courseId)
            ?? throw new NotFoundException($"Course with id {courseId} was not found.");

        var enrollments = await repository.GetByCourseIdAsync(courseId);
        return enrollments.Select(MapToDto);
    }

    public async Task<EnrollmentDto> EnrollAsync(CreateEnrollmentDto dto)
    {
        var studentId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        var course = await courseRepository.GetByIdAsync(dto.CourseId)
            ?? throw new NotFoundException($"Course with id {dto.CourseId} was not found.");

        var existing = await repository.GetByIdAsync(studentId, dto.CourseId);
        if (existing is not null)
            throw new BadRequestException("You are already enrolled in this course.");

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            CourseId = dto.CourseId,
            EnrollmentDate = DateTime.UtcNow
        };

        repository.Create(enrollment);
        await repository.SaveChangesAsync();

        var created = await repository.GetByIdAsync(studentId, dto.CourseId);
        return MapToDto(created!);
    }

    public async Task<EnrollmentDto> UpdateStatusAsync(int courseId, UpdateEnrollmentStatusDto dto)
    {
        var studentId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        var enrollment = await repository.GetByIdAsync(studentId, courseId)
            ?? throw new NotFoundException("Enrollment was not found.");

        enrollment.Status = dto.Status;
        repository.Update(enrollment);
        await repository.SaveChangesAsync();

        return MapToDto(enrollment);
    }

    public async Task UnenrollAsync(int courseId)
    {
        var studentId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        var enrollment = await repository.GetByIdAsync(studentId, courseId)
            ?? throw new NotFoundException("Enrollment was not found.");

        repository.Delete(enrollment);
        await repository.SaveChangesAsync();
    }

    private static EnrollmentDto MapToDto(Enrollment e) => new()
    {
        StudentId = e.StudentId,
        StudentName = e.Student?.FullName ?? string.Empty,
        CourseId = e.CourseId,
        CourseName = e.Course?.CourseName ?? string.Empty,
        EnrollmentDate = e.EnrollmentDate,
        Status = e.Status
    };
}
