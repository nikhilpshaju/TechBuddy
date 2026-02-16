using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class RecommendationRepository : Repository<Recommendation>, IRecommendationRepository
{
    public RecommendationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Recommendation>> GetByPersonaAsync(string persona)
    {
        return await _dbSet
            .Where(r => r.TargetPersona == persona || r.TargetPersona == "All")
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.Priority)
            .ToListAsync();
    }

    public async Task<IEnumerable<Recommendation>> GetActiveRecommendationsAsync()
    {
        return await _dbSet
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.Priority)
            .ToListAsync();
    }
}
