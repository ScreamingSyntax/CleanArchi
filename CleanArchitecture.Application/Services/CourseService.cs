using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Exceptions;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Services;

public class CourseService(ICourseRepository repository, ICurrentUserService currentUser) : ICourseService
{
    public async Task<IEnumerable<CourseDto>> GetAllAsync()
    {
        var courses = await repository.GetAllWithInstructorAsync();
        return courses.Select(MapToDto);
    }

    public async Task<CourseDto> GetByIdAsync(int id)
    {
        var course = await repository.GetByIdWithInstructorAsync(id)
            ?? throw new NotFoundException($"Course with id {id} was not found.");
        return MapToDto(course);
    }

    public async Task<IEnumerable<CourseDto>> GetMyCoursesAsync()
    {
        var userId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");
        var courses = await repository.GetByInstructorIdAsync(userId);
        return courses.Select(MapToDto);
    }

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CourseName))
            throw new ValidationException(nameof(dto.CourseName), "Course name is required.");
        if (dto.Credits <= 0)
            throw new ValidationException(nameof(dto.Credits), "Credits must be greater than zero.");

        var instructorId = currentUser.UserId
            ?? throw new UnauthorizedException("User is not authenticated.");

        var course = new Course
        {
            CourseName = dto.CourseName,
            Description = dto.Description,
            Credits = dto.Credits,
            Level = dto.Level,
            InstructorId = instructorId
        };

        repository.Create(course);
        await repository.SaveChangesAsync();

        var created = await repository.GetByIdWithInstructorAsync(course.CourseId);
        return MapToDto(created!);
    }

    public async Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto)
    {
        var course = await repository.GetByIdWithInstructorAsync(id)
            ?? throw new NotFoundException($"Course with id {id} was not found.");

        if (!currentUser.IsInRole(Roles.Admin) &&
            course.InstructorId != currentUser.UserId)
        {
            throw new ForbiddenException("You are not allowed to update this course.");
        }

        course.CourseName = dto.CourseName;
        course.Description = dto.Description;
        course.Credits = dto.Credits;
        course.Level = dto.Level;

        repository.Update(course);
        await repository.SaveChangesAsync();

        return MapToDto(course);
    }

    public async Task DeleteAsync(int id)
    {
        var course = await repository.GetByIdWithInstructorAsync(id)
            ?? throw new NotFoundException($"Course with id {id} was not found.");

        if (!currentUser.IsInRole(Roles.Admin) &&
            course.InstructorId != currentUser.UserId)
        {
            throw new ForbiddenException("You are not allowed to delete this course.");
        }

        repository.Delete(course);
        await repository.SaveChangesAsync();
    }

    private static CourseDto MapToDto(Course c) => new()
    {
        CourseId = c.CourseId,
        CourseName = c.CourseName,
        Description = c.Description,
        Credits = c.Credits,
        Level = c.Level,
        InstructorId = c.InstructorId,
        InstructorName = c.Instructor?.FullName
    };
}
