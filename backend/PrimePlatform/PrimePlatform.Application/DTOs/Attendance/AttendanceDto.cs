namespace PrimePlatform.Application.DTOs.Attendance;

public class AttendanceDto
{
    public Guid Id { get; set; }

    public Guid EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime AttendanceDate { get; set; }

    public DateTime? ClockInTime { get; set; }

    public DateTime? ClockOutTime { get; set; }

    public decimal TotalHours { get; set; }

    public bool IsLate { get; set; }
}