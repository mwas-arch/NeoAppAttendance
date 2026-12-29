namespace NeoAppAttendance.Api.Models.Entities;

public class Employee
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public Guid? ManagerUserId { get; set; }
    public AppUser? ManagerUser { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public DateTime DateJoinedUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
