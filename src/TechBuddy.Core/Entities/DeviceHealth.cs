namespace TechBuddy.Core.Entities;

public class DeviceHealth : BaseEntity
{
    public string DeviceName { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string OperatingSystem { get; set; } = string.Empty;
    public double DexScore { get; set; }
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    public double DiskUsage { get; set; }
    public string DeviceStatus { get; set; } = "Stable";
    public int ReliabilityScore { get; set; }
    public int PerformanceScore { get; set; }
    public DateTime LastCheckDate { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public ICollection<DeviceIssue> Issues { get; set; } = new List<DeviceIssue>();
}
