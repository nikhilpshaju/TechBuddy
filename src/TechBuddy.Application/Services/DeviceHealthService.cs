using TechBuddy.Core.Entities;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.Application.Services;

public class DeviceHealthService : IDeviceHealthService
{
    private readonly IUnitOfWork _unitOfWork;

    public DeviceHealthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DeviceHealth?> GetDeviceHealthByUserIdAsync(Guid userId)
    {
        var devices = await _unitOfWork.DeviceHealths.GetByUserIdAsync(userId);
        return devices.FirstOrDefault();
    }

    public async Task<IEnumerable<DeviceIssue>> GetDeviceIssuesAsync(Guid deviceId)
    {
        var device = await _unitOfWork.DeviceHealths.GetByIdAsync(deviceId);
        return device?.Issues ?? new List<DeviceIssue>();
    }

    public async Task<bool> RunDiagnosticsAsync(Guid deviceId)
    {
        var device = await _unitOfWork.DeviceHealths.GetByIdAsync(deviceId);
        if (device == null) return false;

        device.LastCheckDate = DateTime.UtcNow;
        await _unitOfWork.DeviceHealths.UpdateAsync(device);
        await _unitOfWork.SaveChangesAsync();
        
        return true;
    }

    public async Task<string> GetRecommendedActionsAsync(Guid deviceId)
    {
        var device = await _unitOfWork.DeviceHealths.GetByIdAsync(deviceId);
        if (device == null) return "Device not found";

        var recommendations = new List<string>();

        if (device.CpuUsage > 80)
            recommendations.Add("Close unnecessary applications to reduce CPU usage");
        
        if (device.MemoryUsage > 85)
            recommendations.Add("Restart your computer to free up memory");
        
        if (device.DiskUsage > 90)
            recommendations.Add("Free up disk space by removing unnecessary files");

        if (device.DexScore < 70)
            recommendations.Add("Run system diagnostics and updates");

        return recommendations.Any() 
            ? string.Join(". ", recommendations) 
            : "Your device is running optimally";
    }
}
