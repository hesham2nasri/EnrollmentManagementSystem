using EnrollmentManagementSystem.DataAccess.Entities;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Interfaces
{
    public interface IRoleRepo : IBaseRepo<Role>
    {
        Task<Role?> GetByNameAsync(string name);
    }
}