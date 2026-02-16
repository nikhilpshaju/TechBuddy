using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class KnowledgeArticleRepository : Repository<KnowledgeArticle>, IKnowledgeArticleRepository
{
    public KnowledgeArticleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<KnowledgeArticle>> GetByCategoryAsync(string category)
    {
        return await _dbSet
            .Where(a => a.Category == category)
            .ToListAsync();
    }

    public async Task<IEnumerable<KnowledgeArticle>> GetByPersonaAsync(string persona)
    {
        return await _dbSet
            .Where(a => a.TargetPersonas.Contains(persona))
            .ToListAsync();
    }

    public async Task<IEnumerable<KnowledgeArticle>> GetFeaturedArticlesAsync()
    {
        return await _dbSet
            .Where(a => a.IsFeatured)
            .OrderByDescending(a => a.ViewCount)
            .ToListAsync();
    }

    public async Task<IEnumerable<KnowledgeArticle>> SearchArticlesAsync(string searchTerm)
    {
        return await _dbSet
            .Where(a => a.Title.Contains(searchTerm) || 
                       a.Content.Contains(searchTerm) ||
                       a.Tags.Any(t => t.Contains(searchTerm)))
            .OrderByDescending(a => a.ViewCount)
            .ToListAsync();
    }
}
