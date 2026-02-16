using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IApplicationRepository : IRepository<Application>
{
    Task<IEnumerable<Application>> GetByCategoryAsync(string category);
    Task<IEnumerable<Application>> GetByPersonaAsync(string persona);
    Task<IEnumerable<Application>> GetPopularApplicationsAsync();
}
