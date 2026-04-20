using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Interfaces;

public interface ICourseRepository : IRepositoryBase<Course>
{
    Task<Course?> GetByIdWithInstructorAsync(int id);
    Task<IEnumerable<Course>> GetAllWithInstructorAsync();
    Task<IEnumerable<Course>> GetByInstructorIdAsync(string instructorId);
}
