using EnrollmentManagementSystem.DataAccess.Context;
using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EnrollmentManagementSystem.DataAccess.Repositories.Implementations
{
    public class RoleRepo : BaseRepo<Role>, IRoleRepo
    {
        private readonly AppDbContext _context;

        public RoleRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Role?> GetByNameAsync(string name)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == name);
        }
    }
}