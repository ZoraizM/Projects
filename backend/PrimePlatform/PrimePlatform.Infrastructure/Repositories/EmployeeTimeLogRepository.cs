using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class EmployeeTimeLogRepository : IEmployeeTimeLogRepository
{
    private readonly PrimeContext context;

    public EmployeeTimeLogRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<List<EmployeeTimeLog>> GetAllAsync()
    {
        return await context.EmployeeTimeLogs
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<EmployeeTimeLog?> GetByIdAsync(Guid id)
    {
        return await context.EmployeeTimeLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<EmployeeTimeLog>> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await context.EmployeeTimeLogs
            .AsNoTracking()
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<EmployeeTimeLog> CreateAsync(EmployeeTimeLog timeLog)
    {
        context.EmployeeTimeLogs.Add(timeLog);
        await context.SaveChangesAsync();

        return timeLog;
    }

    public async Task<EmployeeTimeLog?> UpdateAsync(EmployeeTimeLog timeLog)
    {
        var existingTimeLog =
            await context.EmployeeTimeLogs.FindAsync(timeLog.Id);

        if (existingTimeLog == null)
            return null;

        existingTimeLog.WorkedDate = timeLog.WorkedDate;
        existingTimeLog.WorkedHours = timeLog.WorkedHours;
        existingTimeLog.WorkedDescription = timeLog.WorkedDescription;
        existingTimeLog.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return existingTimeLog;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var timeLog = await context.EmployeeTimeLogs.FindAsync(id);

        if (timeLog == null)
            return false;

        context.EmployeeTimeLogs.Remove(timeLog);
        await context.SaveChangesAsync();

        return true;
    }
}