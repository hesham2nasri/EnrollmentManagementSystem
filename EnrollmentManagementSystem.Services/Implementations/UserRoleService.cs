using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.UserRoles;

namespace EnrollmentManagementSystem.Services.Implementations
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepo _userRoleRepo;
        private readonly IUserRepo _userRepo;
        private readonly IRoleRepo _roleRepo;

        public UserRoleService(
            IUserRoleRepo userRoleRepo,
            IUserRepo userRepo,
            IRoleRepo roleRepo)
        {
            _userRoleRepo = userRoleRepo;
            _userRepo = userRepo;
            _roleRepo = roleRepo;
        }

        public async Task<IEnumerable<UserRoleDto>> GetAllAsync()
        {
            var userRoles = await _userRoleRepo.GetAllAsync();
            return userRoles.Select(MapToDto);
        }

        public async Task<UserRoleDto?> GetByIdAsync(int id)
        {
            var userRole = await _userRoleRepo.GetByIdAsync(id);
            return userRole == null ? null : MapToDto(userRole);
        }

        public async Task<IEnumerable<UserRoleDto>> GetByUserIdAsync(int userId)
        {
            var userRoles = await _userRoleRepo.GetByUserIdAsync(userId);
            return userRoles.Select(MapToDto);
        }

        public async Task<UserRoleDto?> CreateAsync(CreateUserRoleDto dto)
        {
            var user = await _userRepo.GetByIdAsync(dto.UserId);
            if (user == null)
                return null;

            var role = await _roleRepo.GetByIdAsync(dto.RoleId);
            if (role == null)
                return null;

            var existingUserRole = await _userRoleRepo.GetUserRoleAsync(dto.UserId, dto.RoleId);
            if (existingUserRole != null)
                return null;

            var userRole = new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            await _userRoleRepo.AddAsync(userRole);
            await _userRoleRepo.SaveChangesAsync();

            var created = await _userRoleRepo.GetByIdAsync(userRole.Id);
            return created == null ? null : MapToDto(created);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var userRole = await _userRoleRepo.GetByIdAsync(id);
            if (userRole == null)
                return false;

            _userRoleRepo.Delete(userRole);
            await _userRoleRepo.SaveChangesAsync();
            return true;
        }

        private static UserRoleDto MapToDto(UserRole userRole)
        {
            return new UserRoleDto
            {
                Id = userRole.Id,
                UserId = userRole.UserId,
                UserName = userRole.User?.FullName ?? string.Empty,
                RoleId = userRole.RoleId,
                RoleName = userRole.Role?.Name ?? string.Empty
            };
        }
    }
}