namespace TechBuddy.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IDeviceHealthRepository DeviceHealths { get; }
    IApplicationRepository Applications { get; }
    ISupportTicketRepository SupportTickets { get; }
    IKnowledgeArticleRepository KnowledgeArticles { get; }
    IRecommendationRepository Recommendations { get; }
    
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
