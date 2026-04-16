using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using EnrollmentManagementSystem.Services.Interfaces;
using EnrollmentManagementSystem.Shared.DTOS.Roles;

namespace EnrollmentManagementSystem.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepo _roleRepo;

        public RoleService(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public async Task<IEnumerable<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepo.GetAllAsync();
            return roles.Select(MapToDto);
        }

        public async Task<RoleDto?> GetByIdAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            return role == null ? null : MapToDto(role);
        }

        public async Task<RoleDto?> CreateAsync(CreateRoleDto dto)
        {
            var existingRole = await _roleRepo.GetByNameAsync(dto.Name);
            if (existingRole != null)
                return null;

            var role = new Role
            {
                Name = dto.Name
            };

            await _roleRepo.AddAsync(role);
            await _roleRepo.SaveChangesAsync();

            return MapToDto(role);
        }

        public async Task<bool> UpdateAsync(int id, UpdateRoleDto dto)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null)
                return false;

            role.Name = dto.Name;

            _roleRepo.Update(role);
            await _roleRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null)
                return false;

            _roleRepo.Delete(role);
            await _roleRepo.SaveChangesAsync();
            return true;
        }

        private static RoleDto MapToDto(Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name
            };
        }
    }
}