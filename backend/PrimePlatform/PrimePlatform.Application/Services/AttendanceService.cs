using Mapster;
using PrimePlatform.Application.DTOs.Attendance;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository attendanceRepository;

    public AttendanceService(IAttendanceRepository attendanceRepository)
    {
        this.attendanceRepository = attendanceRepository;
    }

    public async Task<List<AttendanceDto>> GetAllAsync()
    {
        var attendances = await attendanceRepository.GetAllAsync();

        return attendances.Adapt<List<AttendanceDto>>();
    }

    public async Task<List<AttendanceDto>> GetByEmployeeIdAsync(Guid employeeId)
    {
        var attendances =
            await attendanceRepository.GetByEmployeeIdAsync(employeeId);

        return attendances.Adapt<List<AttendanceDto>>();
    }

    public async Task<AttendanceDto?> ClockInAsync(ClockInDto dto)
    {
        var existingAttendance =
            await attendanceRepository.GetTodayByEmployeeIdAsync(dto.EmployeeId);

        if (existingAttendance != null)
            return null;

        var now = DateTime.Now;

        var attendance = new Attendance
        {
            EmployeeId = dto.EmployeeId,
            AttendanceDate = now.Date,
            ClockInTime = now,
            IsLate = now.TimeOfDay > new TimeSpan(9, 0, 0)
        };

        var createdAttendance =
            await attendanceRepository.CreateAsync(attendance);

        return createdAttendance.Adapt<AttendanceDto>();
    }

    public async Task<AttendanceDto?> ClockOutAsync(ClockOutDto dto)
    {
        var attendance =
            await attendanceRepository.GetTodayByEmployeeIdAsync(dto.EmployeeId);

        if (attendance == null)
            return null;

        if (attendance.ClockInTime == null)
            return null;

        if (attendance.ClockOutTime != null)
            return null;

        var now = DateTime.Now;

        attendance.ClockOutTime = now;

        var totalHours =
            now - attendance.ClockInTime.Value;

        attendance.TotalHours =
            Math.Round((decimal)totalHours.TotalHours, 2);

        var updatedAttendance =
            await attendanceRepository.UpdateAsync(attendance);

        return updatedAttendance?.Adapt<AttendanceDto>();
    }
}