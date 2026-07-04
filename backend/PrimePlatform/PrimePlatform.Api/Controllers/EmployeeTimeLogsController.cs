using Microsoft.AspNetCore.Mvc;
using PrimePlatform.Application.DTOs;
using PrimePlatform.Application.DTOs.Employee;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeeTimeLogsController : ControllerBase
{
    private readonly IEmployeeTimeLogService timeLogService;

    public EmployeeTimeLogsController(IEmployeeTimeLogService timeLogService)
    {
        this.timeLogService = timeLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await timeLogService.GetAllAsync();

        return Ok(logs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var log = await timeLogService.GetByIdAsync(id);

        if (log == null)
            return NotFound();

        return Ok(log);
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId)
    {
        var logs = await timeLogService.GetByEmployeeIdAsync(employeeId);

        return Ok(logs);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeTimeLogDto dto)
    {
        var log = await timeLogService.CreateAsync(dto);

        return Ok(log);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateEmployeeTimeLogDto dto)
    {
        var log = await timeLogService.UpdateAsync(id, dto);

        if (log == null)
            return NotFound();

        return Ok(log);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await timeLogService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}