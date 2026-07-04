using Microsoft.AspNetCore.Mvc;
using PrimePlatform.Application.DTOs.JobPosition;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesignationController : ControllerBase
{
    private readonly IDesignationService designationService;

    public DesignationController(IDesignationService designationService)
    {
        this.designationService = designationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var designation = await designationService.GetAllAsync();

        return Ok(designation);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var designation = await designationService.GetByIdAsync(id);

        if (designation == null)
            return NotFound();

        return Ok(designation);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDesignationDto dto)
    {
        var designation = await designationService.CreateAsync(dto);

        return Ok(designation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateDesignationDto dto)
    {
        var designation = await designationService.UpdateAsync(id, dto);

        if (designation == null)
            return NotFound();

        return Ok(designation);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await designationService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}