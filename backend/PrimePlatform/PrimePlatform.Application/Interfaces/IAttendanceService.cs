using PrimePlatform.Application.DTOs.Attendance;

namespace PrimePlatform.Application.Interfaces.Services;

public interface IAttendanceService
{
    Task<List<AttendanceDto>> GetAllAsync();

    Task<List<AttendanceDto>> GetByEmployeeIdAsync(Guid employeeId);

    Task<AttendanceDto?> ClockInAsync(ClockInDto dto);

    Task<AttendanceDto?> ClockOutAsync(ClockOutDto dto);
}