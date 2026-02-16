using Microsoft.AspNetCore.Mvc;
using TechBuddy.Application.DTOs;
using TechBuddy.Core.Interfaces;

namespace TechBuddy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceHealthController : ControllerBase
{
    private readonly IDeviceHealthService _deviceHealthService;
    private readonly IUnitOfWork _unitOfWork;

    public DeviceHealthController(IDeviceHealthService deviceHealthService, IUnitOfWork unitOfWork)
    {
        _deviceHealthService = deviceHealthService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<DeviceHealthDto>> GetDeviceHealthByUserId(Guid userId)
    {
        var device = await _deviceHealthService.GetDeviceHealthByUserIdAsync(userId);
        if (device == null)
            return NotFound("Device not found for user");

        var deviceDto = new DeviceHealthDto
        {
            Id = device.Id,
            DeviceName = device.DeviceName,
            DeviceModel = device.DeviceModel,
            SerialNumber = device.SerialNumber,
            OperatingSystem = device.OperatingSystem,
            DexScore = device.DexScore,
            CpuUsage = device.CpuUsage,
            MemoryUsage = device.MemoryUsage,
            DiskUsage = device.DiskUsage,
            DeviceStatus = device.DeviceStatus,
            ReliabilityScore = device.ReliabilityScore,
            PerformanceScore = device.PerformanceScore,
            LastCheckDate = device.LastCheckDate,
            Issues = device.Issues.Select(i => new DeviceIssueDto
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Severity = i.Severity,
                Category = i.Category,
                IsResolved = i.IsResolved,
                RecommendedAction = i.RecommendedAction
            }).ToList()
        };

        return Ok(deviceDto);
    }

    [HttpGet("{deviceId}/recommendations")]
    public async Task<ActionResult<string>> GetRecommendations(Guid deviceId)
    {
        var recommendations = await _deviceHealthService.GetRecommendedActionsAsync(deviceId);
        return Ok(new { recommendations });
    }

    [HttpPost("{deviceId}/diagnostics")]
    public async Task<ActionResult> RunDiagnostics(Guid deviceId)
    {
        var result = await _deviceHealthService.RunDiagnosticsAsync(deviceId);
        if (!result)
            return NotFound("Device not found");

        return Ok(new { message = "Diagnostics completed successfully" });
    }

    [HttpGet("unhealthy")]
    public async Task<ActionResult<IEnumerable<DeviceHealthDto>>> GetUnhealthyDevices()
    {
        var devices = await _unitOfWork.DeviceHealths.GetUnhealthyDevicesAsync();
        var deviceDtos = devices.Select(d => new DeviceHealthDto
        {
            Id = d.Id,
            DeviceName = d.DeviceName,
            DeviceModel = d.DeviceModel,
            SerialNumber = d.SerialNumber,
            DexScore = d.DexScore,
            DeviceStatus = d.DeviceStatus
        });

        return Ok(deviceDtos);
    }
}
