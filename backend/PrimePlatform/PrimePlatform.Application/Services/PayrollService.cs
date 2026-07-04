using Mapster;
using PrimePlatform.Application.DTOs.Payroll;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Services;

public class PayrollService : IPayrollService
{
    private readonly IPayrollRepository payrollRepository;
    private readonly IEmployeeRepository employeeRepository;

    public PayrollService(
        IPayrollRepository payrollRepository,
        IEmployeeRepository employeeRepository)
    {
        this.payrollRepository = payrollRepository;
        this.employeeRepository = employeeRepository;
    }

    public async Task<List<PayrollDto>> GetAllAsync()
    {
        var payrollRecords = await payrollRepository.GetAllAsync();

        return payrollRecords.Adapt<List<PayrollDto>>();
    }

    public async Task<PayrollDto?> GetByIdAsync(Guid id)
    {
        var payrollRecord = await payrollRepository.GetByIdAsync(id);

        return payrollRecord?.Adapt<PayrollDto>();
    }

    public async Task<List<PayrollDto>> GetByEmployeeIdAsync(Guid employeeId)
    {
        var payrollRecords = await payrollRepository.GetByEmployeeIdAsync(employeeId);

        return payrollRecords.Adapt<List<PayrollDto>>();
    }

    public async Task<PayrollDto?> GenerateAsync(GeneratePayrollDto dto)
    {
        var employee = await employeeRepository.GetByIdAsync(dto.EmployeeId);

        if (employee == null)
            return null;

        var basicSalary = employee.Salary;

        var netSalary = basicSalary + dto.Bonus - dto.Deductions;

        var payrollRecord = new Payroll
        {
            EmployeeId = dto.EmployeeId,
            PayPeriodStart = dto.PayPeriodStart,
            PayPeriodEnd = dto.PayPeriodEnd,
            BasicSalary = basicSalary,
            Bonus = dto.Bonus,
            Deductions = dto.Deductions,
            NetSalary = netSalary
        };

        var createdPayroll = await payrollRepository.CreateAsync(payrollRecord);

        return createdPayroll.Adapt<PayrollDto>();
    }
}