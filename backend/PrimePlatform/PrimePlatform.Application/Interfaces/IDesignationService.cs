using PrimePlatform.Application.DTOs.JobPosition;

namespace PrimePlatform.Application.Interfaces.Services;

public interface IDesignationService
{
    Task<List<DesignationDto>> GetAllAsync();
    Task<DesignationDto?> GetByIdAsync(Guid id);
    Task<DesignationDto> CreateAsync(CreateDesignationDto dto);
    Task<DesignationDto?> UpdateAsync(Guid id, UpdateDesignationDto dto);
    Task<bool> DeleteAsync(Guid id);
}