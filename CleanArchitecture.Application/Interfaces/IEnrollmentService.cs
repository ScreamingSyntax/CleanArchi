using CleanArchitecture.Application.DTOs;

namespace CleanArchitecture.Application.Interfaces;

public interface IEnrollmentService
{
    Task<IEnumerable<EnrollmentDto>> GetAllAsync();
    Task<IEnumerable<EnrollmentDto>> GetMyEnrollmentsAsync();
    Task<IEnumerable<EnrollmentDto>> GetByCourseIdAsync(int courseId);
    Task<EnrollmentDto> EnrollAsync(CreateEnrollmentDto dto);
    Task<EnrollmentDto> UpdateStatusAsync(int courseId, UpdateEnrollmentStatusDto dto);
    Task UnenrollAsync(int courseId);
}
