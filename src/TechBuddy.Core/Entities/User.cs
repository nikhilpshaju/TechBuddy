namespace TechBuddy.Core.Entities;

public class User : BaseEntity
{
    public string EmployeeId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Persona { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<DeviceHealth> Devices { get; set; } = new List<DeviceHealth>();
    public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
}
