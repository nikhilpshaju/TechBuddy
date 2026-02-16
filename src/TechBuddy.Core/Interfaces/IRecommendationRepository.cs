using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IRecommendationRepository : IRepository<Recommendation>
{
    Task<IEnumerable<Recommendation>> GetByPersonaAsync(string persona);
    Task<IEnumerable<Recommendation>> GetActiveRecommendationsAsync();
}
