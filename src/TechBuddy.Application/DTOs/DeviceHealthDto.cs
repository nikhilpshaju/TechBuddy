namespace TechBuddy.Application.DTOs;

public class DeviceHealthDto
{
    public Guid Id { get; set; }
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
    public List<DeviceIssueDto> Issues { get; set; } = new();
}

public class DeviceIssueDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = "Low";
    public string Category { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public string? RecommendedAction { get; set; }
}
