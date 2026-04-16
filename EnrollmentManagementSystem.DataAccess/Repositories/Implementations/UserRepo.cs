using EnrollmentManagementSystem.DataAccess.Context;
using EnrollmentManagementSystem.DataAccess.Entities;
using EnrollmentManagementSystem.DataAccess.Repositories.Implementations;
using EnrollmentManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UserRepo : BaseRepo<User>, IUserRepo
{
    private readonly AppDbContext _context;

    public UserRepo(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}