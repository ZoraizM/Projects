using PrimePlatform.Application.DTOs;

namespace PrimePlatform.Application.Interfaces.Services;

public interface ILeaveRequestService
{
    Task<List<LeaveRequestDto>> GetAllAsync();

    Task<LeaveRequestDto?> GetByIdAsync(Guid id);

    Task<List<LeaveRequestDto>> GetByEmployeeIdAsync(Guid employeeId);

    Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto);

    Task<LeaveRequestDto?> UpdateStatusAsync(Guid id, UpdateLeaveRequestStatusDto dto);

    Task<bool> DeleteAsync(Guid id);
}