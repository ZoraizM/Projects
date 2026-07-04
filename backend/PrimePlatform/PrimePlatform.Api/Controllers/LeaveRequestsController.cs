using Microsoft.AspNetCore.Mvc;
using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService leaveRequestService;

    public LeaveRequestsController(ILeaveRequestService leaveRequestService)
    {
        this.leaveRequestService = leaveRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var leaveRequests = await leaveRequestService.GetAllAsync();

        return Ok(leaveRequests);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var leaveRequest = await leaveRequestService.GetByIdAsync(id);

        if (leaveRequest == null)
            return NotFound();

        return Ok(leaveRequest);
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId)
    {
        var leaveRequests =
            await leaveRequestService.GetByEmployeeIdAsync(employeeId);

        return Ok(leaveRequests);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequestDto dto)
    {
        var leaveRequest = await leaveRequestService.CreateAsync(dto);

        return Ok(leaveRequest);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        UpdateLeaveRequestStatusDto dto)
    {
        var leaveRequest =
            await leaveRequestService.UpdateStatusAsync(id, dto);

        if (leaveRequest == null)
            return NotFound();

        return Ok(leaveRequest);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await leaveRequestService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}