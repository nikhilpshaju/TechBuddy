using Microsoft.EntityFrameworkCore;
using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;
using TechBuddy.Infrastructure.Data;

namespace TechBuddy.Infrastructure.Repositories;

public class DeviceHealthRepository : Repository<DeviceHealth>, IDeviceHealthRepository
{
    public DeviceHealthRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DeviceHealth>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet
            .Include(d => d.Issues)
            .Where(d => d.UserId == userId)
            .ToListAsync();
    }

    public async Task<DeviceHealth?> GetBySerialNumberAsync(string serialNumber)
    {
        return await _dbSet
            .Include(d => d.Issues)
            .Include(d => d.User)
            .FirstOrDefaultAsync(d => d.SerialNumber == serialNumber);
    }

    public async Task<IEnumerable<DeviceHealth>> GetUnhealthyDevicesAsync()
    {
        return await _dbSet
            .Include(d => d.Issues)
            .Include(d => d.User)
            .Where(d => d.DeviceStatus != "Stable" || d.DexScore < 70)
            .ToListAsync();
    }
}
