namespace NeoAppAttendance.Api.Models.Entities;

public class Attendance
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CompanyId { get; set; }
    public Guid EmployeeId { get; set; }

    public Company Company { get; set; } = null!;
    public Employee Employee { get; set; } = null!;

    // Clock-in information
    public DateTime ClockInUtc { get; set; }
    public Guid ClockInStationId { get; set; }
    public Station ClockInStation { get; set; } = null!;
    public double ClockInLatitude { get; set; }
    public double ClockInLongitude { get; set; }
    public double ClockInAccuracyMeters { get; set; }
    public string ClockInDeviceIdentifier { get; set; } = string.Empty;
    public string ClockInBiometricProof { get; set; } = string.Empty;

    // Clock-out information
    public DateTime? ClockOutUtc { get; set; }
    public Guid? ClockOutStationId { get; set; }
    public Station? ClockOutStation { get; set; }
    public double? ClockOutLatitude { get; set; }
    public double? ClockOutLongitude { get; set; }
    public double? ClockOutAccuracyMeters { get; set; }
    public string? ClockOutDeviceIdentifier { get; set; }
    public string? ClockOutBiometricProof { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
