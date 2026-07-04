using Microsoft.AspNetCore.Mvc;
using PrimePlatform.Application.DTOs.Payroll;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService payrollService;

    public PayrollController(IPayrollService payrollService)
    {
        this.payrollService = payrollService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var payrollRecords = await payrollService.GetAllAsync();

        return Ok(payrollRecords);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var payrollRecord = await payrollService.GetByIdAsync(id);

        if (payrollRecord == null)
            return NotFound();

        return Ok(payrollRecord);
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<IActionResult> GetByEmployeeId(Guid employeeId)
    {
        var payrollRecords =
            await payrollService.GetByEmployeeIdAsync(employeeId);

        return Ok(payrollRecords);
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate(GeneratePayrollDto dto)
    {
        var payrollRecord = await payrollService.GenerateAsync(dto);

        if (payrollRecord == null)
            return BadRequest("Employee not found.");

        return Ok(payrollRecord);
    }
}