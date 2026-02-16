using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IKnowledgeArticleRepository : IRepository<KnowledgeArticle>
{
    Task<IEnumerable<KnowledgeArticle>> GetByCategoryAsync(string category);
    Task<IEnumerable<KnowledgeArticle>> GetByPersonaAsync(string persona);
    Task<IEnumerable<KnowledgeArticle>> GetFeaturedArticlesAsync();
    Task<IEnumerable<KnowledgeArticle>> SearchArticlesAsync(string searchTerm);
}
