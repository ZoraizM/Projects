using PrimePlatform.Application.DTOs.Payroll;

namespace PrimePlatform.Application.Interfaces.Services;

public interface IPayrollService
{
    Task<List<PayrollDto>> GetAllAsync();

    Task<PayrollDto?> GetByIdAsync(Guid id);

    Task<List<PayrollDto>> GetByEmployeeIdAsync(Guid employeeId);

    Task<PayrollDto?> GenerateAsync(GeneratePayrollDto dto);
}