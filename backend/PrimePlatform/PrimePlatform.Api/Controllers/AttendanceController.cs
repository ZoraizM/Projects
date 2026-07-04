using Microsoft.AspNetCore.Mvc;
using PrimePlatform.Application.DTOs.Attendance;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService attendanceService;

    public AttendanceController(IAttendanceService attendanceService)
    {
        this.attendanceService = attendanceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var attendances = await attendanceService.GetAllAsync();

        return Ok(attendances);
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId)
    {
        var attendances =
            await attendanceService.GetByEmployeeIdAsync(employeeId);

        return Ok(attendances);
    }

    [HttpPost("clock-in")]
    public async Task<IActionResult> ClockIn(ClockInDto dto)
    {
        var attendance = await attendanceService.ClockInAsync(dto);

        if (attendance == null)
            return BadRequest("Employee has already clocked in today.");

        return Ok(attendance);
    }

    [HttpPost("clock-out")]
    public async Task<IActionResult> ClockOut(ClockOutDto dto)
    {
        var attendance = await attendanceService.ClockOutAsync(dto);

        if (attendance == null)
            return BadRequest("Clock out failed. Employee may not have clocked in or has already clocked out.");

        return Ok(attendance);
    }
}