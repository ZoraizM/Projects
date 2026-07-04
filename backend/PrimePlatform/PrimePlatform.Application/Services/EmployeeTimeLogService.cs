using Mapster;
using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.DTOs.Employee;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Services;

public class EmployeeTimeLogService : IEmployeeTimeLogService
{
    private readonly IEmployeeTimeLogRepository timeLogRepository;

    public EmployeeTimeLogService(IEmployeeTimeLogRepository timeLogRepository)
    {
        this.timeLogRepository = timeLogRepository;
    }

    public async Task<List<EmployeeTimeLogDto>> GetAllAsync()
    {
        var logs = await timeLogRepository.GetAllAsync();

        return logs.Adapt<List<EmployeeTimeLogDto>>();
    }

    public async Task<EmployeeTimeLogDto?> GetByIdAsync(Guid id)
    {
        var log = await timeLogRepository.GetByIdAsync(id);

        return log?.Adapt<EmployeeTimeLogDto>();
    }

    public async Task<List<EmployeeTimeLogDto>> GetByEmployeeIdAsync(Guid employeeId)
    {
        var logs = await timeLogRepository.GetByEmployeeIdAsync(employeeId);

        return logs.Adapt<List<EmployeeTimeLogDto>>();
    }

    public async Task<EmployeeTimeLogDto> CreateAsync(CreateEmployeeTimeLogDto dto)
    {
        var timeLog = dto.Adapt<EmployeeTimeLog>();

        var createdLog = await timeLogRepository.CreateAsync(timeLog);

        return createdLog.Adapt<EmployeeTimeLogDto>();
    }

    public async Task<EmployeeTimeLogDto?> UpdateAsync(Guid id, UpdateEmployeeTimeLogDto dto)
    {
        var timeLog = dto.Adapt<EmployeeTimeLog>();
        timeLog.Id = id;

        var updatedLog = await timeLogRepository.UpdateAsync(timeLog);

        return updatedLog?.Adapt<EmployeeTimeLogDto>();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await timeLogRepository.DeleteAsync(id);
    }
}