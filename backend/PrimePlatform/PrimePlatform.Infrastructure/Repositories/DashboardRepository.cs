using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.DTOs.Dashboard;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Enums;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly PrimeContext context;

    public DashboardRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return new DashboardSummaryDto
        {
            TotalEmployees = await context.Employees
                .AsNoTracking()
                .CountAsync(),
            TotalDepartments = await context.Departments
                .AsNoTracking()
                .CountAsync(),
            PendingLeaveRequests = await context.LeaveRequests
                .AsNoTracking()
                .CountAsync(x => x.Status == LeaveStatus.Pending),
            ApprovedLeaveRequests = await context.LeaveRequests
                .AsNoTracking()
                .CountAsync(x => x.Status == LeaveStatus.Approved),
            TotalLoggedHours = await context.EmployeeTimeLogs
                .AsNoTracking()
                .SumAsync(x => x.WorkedHours)
        };
    }
}