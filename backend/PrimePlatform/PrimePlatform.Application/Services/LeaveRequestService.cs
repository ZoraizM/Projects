using Mapster;
using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository leaveRequestRepository;

    public LeaveRequestService(ILeaveRequestRepository leaveRequestRepository)
    {
        this.leaveRequestRepository = leaveRequestRepository;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        var leaveRequests = await leaveRequestRepository.GetAllAsync();

        return leaveRequests.Adapt<List<LeaveRequestDto>>();
    }

    public async Task<LeaveRequestDto?> GetByIdAsync(Guid id)
    {
        var leaveRequest = await leaveRequestRepository.GetByIdAsync(id);

        return leaveRequest?.Adapt<LeaveRequestDto>();
    }

    public async Task<List<LeaveRequestDto>> GetByEmployeeIdAsync(Guid employeeId)
    {
        var leaveRequests = await leaveRequestRepository.GetByEmployeeIdAsync(employeeId);

        return leaveRequests.Adapt<List<LeaveRequestDto>>();
    }

    public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto dto)
    {
        var leaveRequest = dto.Adapt<LeaveRequest>();

        var createdLeaveRequest = await leaveRequestRepository.CreateAsync(leaveRequest);

        return createdLeaveRequest.Adapt<LeaveRequestDto>();
    }

    public async Task<LeaveRequestDto?> UpdateStatusAsync(Guid id, UpdateLeaveRequestStatusDto dto)
    {
        var updatedLeaveRequest =
            await leaveRequestRepository.UpdateStatusAsync(id, dto.Status);

        return updatedLeaveRequest?.Adapt<LeaveRequestDto>();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await leaveRequestRepository.DeleteAsync(id);
    }
}