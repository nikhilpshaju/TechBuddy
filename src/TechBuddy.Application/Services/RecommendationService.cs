using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using AppEntity = TechBuddy.Core.Entities.Application;

namespace TechBuddy.Application.Services;

public class RecommendationService : IRecommendationService
{
    private readonly IUnitOfWork _unitOfWork;

    public RecommendationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Recommendation>> GetPersonalizedRecommendationsAsync(string userId, string persona)
    {
        var recommendations = await _unitOfWork.Recommendations.GetByPersonaAsync(persona);
        return recommendations.Take(5);
    }

    public async Task<IEnumerable<AppEntity>> GetRecommendedApplicationsAsync(string persona)
    {
        return await _unitOfWork.Applications.GetByPersonaAsync(persona);
    }

    public async Task<IEnumerable<KnowledgeArticle>> GetRecommendedArticlesAsync(string persona)
    {
        return await _unitOfWork.KnowledgeArticles.GetByPersonaAsync(persona);
    }
}
