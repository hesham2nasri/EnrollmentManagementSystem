using EnrollmentManagementSystem.DataAccess.Entities;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface IEnrollmentRepo : IBaseRepo<Enrollment>
    {
        Task<Enrollment?> GetEnrollmentAsync(int studentId, int courseId);
        Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Enrollment>> GetByCourseIdAsync(int courseId);
    }
}