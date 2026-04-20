using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<CourseDto>> GetAllAsync();
    Task<CourseDto> GetByIdAsync(int id);
    Task<IEnumerable<CourseDto>> GetMyCoursesAsync();
    Task<CourseDto> CreateAsync(CreateCourseDto dto);
    Task<CourseDto> UpdateAsync(int id, UpdateCourseDto dto);
    Task DeleteAsync(int id);
}
