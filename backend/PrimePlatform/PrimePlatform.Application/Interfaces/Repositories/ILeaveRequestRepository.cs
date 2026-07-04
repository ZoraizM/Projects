using PrimePlatform.Domain.Entities;
using PrimePlatform.Domain.Enums;

namespace PrimePlatform.Application.Interfaces.Repositories;

public interface ILeaveRequestRepository
{
    Task<List<LeaveRequest>> GetAllAsync();

    Task<LeaveRequest?> GetByIdAsync(Guid id);

    Task<List<LeaveRequest>> GetByEmployeeIdAsync(Guid employeeId);

    Task<LeaveRequest> CreateAsync(LeaveRequest leaveRequest);

    Task<LeaveRequest?> UpdateStatusAsync(Guid id, LeaveStatus status);

    Task<bool> DeleteAsync(Guid id);
}