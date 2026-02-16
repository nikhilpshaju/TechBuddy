using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmployeeIdAsync(string employeeId);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByPersonaAsync(string persona);
}
