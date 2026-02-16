using Microsoft.EntityFrameworkCore.Storage;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(
        ApplicationDbContext context,
        IUserRepository users,
        IDeviceHealthRepository deviceHealths,
        IApplicationRepository applications,
        ISupportTicketRepository supportTickets,
        IKnowledgeArticleRepository knowledgeArticles,
        IRecommendationRepository recommendations)
    {
        _context = context;
        Users = users;
        DeviceHealths = deviceHealths;
        Applications = applications;
        SupportTickets = supportTickets;
        KnowledgeArticles = knowledgeArticles;
        Recommendations = recommendations;
    }

    public IUserRepository Users { get; }
    public IDeviceHealthRepository DeviceHealths { get; }
    public IApplicationRepository Applications { get; }
    public ISupportTicketRepository SupportTickets { get; }
    public IKnowledgeArticleRepository KnowledgeArticles { get; }
    public IRecommendationRepository Recommendations { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
