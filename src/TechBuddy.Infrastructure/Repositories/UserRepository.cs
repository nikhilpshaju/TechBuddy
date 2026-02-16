using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmployeeIdAsync(string employeeId)
    {
        return await _dbSet
            .Include(u => u.Devices)
            .Include(u => u.SupportTickets)
            .FirstOrDefaultAsync(u => u.EmployeeId == employeeId);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Include(u => u.Devices)
            .Include(u => u.SupportTickets)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetByPersonaAsync(string persona)
    {
        return await _dbSet
            .Where(u => u.Persona == persona)
            .ToListAsync();
    }
}
