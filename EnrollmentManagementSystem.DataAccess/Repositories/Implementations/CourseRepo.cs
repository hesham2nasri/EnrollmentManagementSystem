using EnrollmentManagementSystem.DataAccess.Context;
using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Implementations
{
    public class CourseRepo : BaseRepo<Course>, ICourseRepo
    {
        private readonly AppDbContext _context;

        public CourseRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetByInstructorIdAsync(int instructorId)
        {
            return await _context.Courses
                .Where(c => c.InstructorId == instructorId)
                .ToListAsync();
        }
    }
}