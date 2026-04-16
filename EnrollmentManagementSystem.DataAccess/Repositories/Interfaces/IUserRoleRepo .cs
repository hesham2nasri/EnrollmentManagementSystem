using EnrollmentManagementSystem.DataAccess.Entities;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface IUserRoleRepo : IBaseRepo<UserRole>
    {
        Task<UserRole?> GetUserRoleAsync(int userId, int roleId);
        Task<IEnumerable<UserRole>> GetByUserIdAsync(int userId);
    }
}