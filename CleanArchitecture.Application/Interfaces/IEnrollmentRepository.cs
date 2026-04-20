using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Interfaces;

public interface IEnrollmentRepository : IRepositoryBase<Enrollment>
{
    Task<Enrollment?> GetByIdAsync(string studentId, int courseId);
    Task<IEnumerable<Enrollment>> GetByStudentIdAsync(string studentId);
    Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId);
    Task<IEnumerable<Enrollment>> GetAllWithDetailsAsync();
}
