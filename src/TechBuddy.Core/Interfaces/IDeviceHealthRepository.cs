using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IDeviceHealthRepository : IRepository<DeviceHealth>
{
    Task<IEnumerable<DeviceHealth>> GetByUserIdAsync(Guid userId);
    Task<DeviceHealth?> GetBySerialNumberAsync(string serialNumber);
    Task<IEnumerable<DeviceHealth>> GetUnhealthyDevicesAsync();
}
