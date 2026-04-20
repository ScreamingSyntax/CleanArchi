using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories;

public class CourseRepository(AppDbContext context)
    : RepositoryBase<Course>(context), ICourseRepository
{
    public async Task<Course?> GetByIdWithInstructorAsync(int id) =>
        await FindByCondition(c => c.CourseId == id)
            .Include(c => c.Instructor)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<Course>> GetAllWithInstructorAsync() =>
        await FindAll()
            .Include(c => c.Instructor)
            .ToListAsync();

    public async Task<IEnumerable<Course>> GetByInstructorIdAsync(string instructorId) =>
        await FindByCondition(c => c.InstructorId == instructorId)
            .Include(c => c.Instructor)
            .ToListAsync();
}
