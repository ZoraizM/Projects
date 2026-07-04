using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.DTOs.Employee;

namespace PrimePlatform.Application.Interfaces.Services;

public interface IEmployeeTimeLogService
{
    Task<List<EmployeeTimeLogDto>> GetAllAsync();

    Task<EmployeeTimeLogDto?> GetByIdAsync(Guid id);

    Task<List<EmployeeTimeLogDto>> GetByEmployeeIdAsync(Guid employeeId);

    Task<EmployeeTimeLogDto> CreateAsync(CreateEmployeeTimeLogDto dto);

    Task<EmployeeTimeLogDto?> UpdateAsync(Guid id, UpdateEmployeeTimeLogDto dto);

    Task<bool> DeleteAsync(Guid id);
}