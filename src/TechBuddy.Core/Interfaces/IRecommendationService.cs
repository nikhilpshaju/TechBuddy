using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IRecommendationService
{
    Task<IEnumerable<Recommendation>> GetPersonalizedRecommendationsAsync(string userId, string persona);
    Task<IEnumerable<Application>> GetRecommendedApplicationsAsync(string persona);
    Task<IEnumerable<KnowledgeArticle>> GetRecommendedArticlesAsync(string persona);
}
