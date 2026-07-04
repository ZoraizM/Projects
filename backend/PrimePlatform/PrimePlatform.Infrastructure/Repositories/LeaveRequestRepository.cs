using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Domain.Enums;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly PrimeContext context;

    public LeaveRequestRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<List<LeaveRequest>> GetAllAsync()
    {
        return await context.LeaveRequests
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<LeaveRequest?> GetByIdAsync(Guid id)
    {
        return await context.LeaveRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await context.LeaveRequests
            .AsNoTracking()
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync();
    }

    public async Task<LeaveRequest> CreateAsync(LeaveRequest leaveRequest)
    {
        context.LeaveRequests.Add(leaveRequest);
        await context.SaveChangesAsync();

        return leaveRequest;
    }

    public async Task<LeaveRequest?> UpdateStatusAsync(Guid id, LeaveStatus status)
    {
        var leaveRequest = await context.LeaveRequests
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (leaveRequest == null)
            return null;

        leaveRequest.Status = status;
        leaveRequest.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return leaveRequest;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var leaveRequest = await context.LeaveRequests.FindAsync(id);

        if (leaveRequest == null)
            return false;

        context.LeaveRequests.Remove(leaveRequest);
        await context.SaveChangesAsync();

        return true;
    }
}