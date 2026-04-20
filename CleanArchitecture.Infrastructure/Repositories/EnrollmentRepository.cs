using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public class EnrollmentRepository(AppDbContext context)
    : RepositoryBase<Enrollment>(context), IEnrollmentRepository
{
    public async Task<Enrollment?> GetByIdAsync(string studentId, int courseId) =>
        await FindByCondition(e => e.StudentId == studentId && e.CourseId == courseId)
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(string studentId) =>
        await FindByCondition(e => e.StudentId == studentId)
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToListAsync();

    public async Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId) =>
        await FindByCondition(e => e.CourseId == courseId)
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToListAsync();

    public async Task<IEnumerable<Enrollment>> GetAllWithDetailsAsync() =>
        await FindAll()
            .Include(e => e.Student)
            .Include(e => e.Course)
            .ToListAsync();
}
