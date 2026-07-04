using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly PrimeContext context;

    public AttendanceRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<List<Attendance>> GetAllAsync()
    {
        return await context.Attendances
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Attendance?> GetByIdAsync(Guid id)
    {
        return await context.Attendances
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Attendance>> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await context.Attendances
            .AsNoTracking()
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.AttendanceDate)
            .ToListAsync();
    }

    public async Task<Attendance?> GetTodayByEmployeeIdAsync(Guid employeeId)
    {
        var today = DateTime.Today;

        return await context.Attendances
            .AsNoTracking()
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x =>
                x.EmployeeId == employeeId &&
                x.AttendanceDate.Date == today);
    }

    public async Task<Attendance> CreateAsync(Attendance attendance)
    {
        context.Attendances.Add(attendance);
        await context.SaveChangesAsync();

        var createdAttendance = await GetByIdAsync(attendance.Id);

        return createdAttendance!;
    }

    public async Task<Attendance?> UpdateAsync(Attendance attendance)
    {
        var existingAttendance =
            await context.Attendances.FindAsync(attendance.Id);

        if (existingAttendance == null)
            return null;

        existingAttendance.ClockOutTime = attendance.ClockOutTime;
        existingAttendance.TotalHours = attendance.TotalHours;
        existingAttendance.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return await GetByIdAsync(existingAttendance.Id);
    }
}