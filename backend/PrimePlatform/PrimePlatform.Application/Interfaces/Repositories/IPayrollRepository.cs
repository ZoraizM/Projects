using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Interfaces.Repositories;

public interface IPayrollRepository
{
    Task<List<Payroll>> GetAllAsync();

    Task<Payroll?> GetByIdAsync(Guid id);

    Task<List<Payroll>> GetByEmployeeIdAsync(Guid employeeId);

    Task<Payroll> CreateAsync(Payroll payroll);
}