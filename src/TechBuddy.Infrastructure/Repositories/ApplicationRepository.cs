using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class ApplicationRepository : Repository<Application>, IApplicationRepository
{
    public ApplicationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Application>> GetByCategoryAsync(string category)
    {
        return await _dbSet
            .Where(a => a.Category == category)
            .ToListAsync();
    }

    public async Task<IEnumerable<Application>> GetByPersonaAsync(string persona)
    {
        return await _dbSet
            .Where(a => a.TargetPersonas.Contains(persona))
            .ToListAsync();
    }

    public async Task<IEnumerable<Application>> GetPopularApplicationsAsync()
    {
        return await _dbSet
            .Where(a => a.IsPopular)
            .ToListAsync();
    }
}
