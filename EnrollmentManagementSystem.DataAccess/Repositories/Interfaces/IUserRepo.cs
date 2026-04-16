using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;

namespace EnrollmentManagementSystem.Services.Interfaces
{
    public interface IUserRepo : IBaseRepo<User>
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
