using EnrollmentManagementSystem.Shared.DTOS.UserRoles;

namespace EnrollmentManagementSystem.Services.Interfaces
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRoleDto>> GetAllAsync();
        Task<UserRoleDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId);
        Task<UserRoleDto?> CreateAsync(CreateUserRoleDto dto);
        Task<bool> DeleteAsync(int id);
    }
}