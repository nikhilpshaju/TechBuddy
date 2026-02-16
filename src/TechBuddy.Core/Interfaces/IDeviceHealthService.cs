using TechBuddy.Core.Entities;

namespace TechBuddy.Core.Interfaces;

public interface IDeviceHealthService
{
    Task<DeviceHealth?> GetDeviceHealthByUserIdAsync(Guid userId);
    Task<IEnumerable<DeviceIssue>> GetDeviceIssuesAsync(Guid deviceId);
    Task<bool> RunDiagnosticsAsync(Guid deviceId);
    Task<string> GetRecommendedActionsAsync(Guid deviceId);
}
