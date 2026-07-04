using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class PayrollRepository : IPayrollRepository
{
    private readonly PrimeContext context;

    public PayrollRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<List<Payroll>> GetAllAsync()
    {
        return await context.Payrolls
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Payroll?> GetByIdAsync(Guid id)
    {
        return await context.Payrolls
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Payroll>> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await context.Payrolls
            .AsNoTracking()
            .Include(x => x.Employee)
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.GeneratedOn)
            .ToListAsync();
    }

    public async Task<Payroll> CreateAsync(Payroll payroll)
    {
        context.Payrolls.Add(payroll);
        await context.SaveChangesAsync();

        var createdPayroll = await GetByIdAsync(payroll.Id);

        return createdPayroll!;
    }
}