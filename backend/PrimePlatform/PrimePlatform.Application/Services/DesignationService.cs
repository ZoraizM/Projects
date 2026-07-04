using Mapster;
using PrimePlatform.Application.DTOs.JobPosition;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Services;

public class DesignationService : IDesignationService
{
    private readonly IDesignationRepository designationRepository;

    public DesignationService(IDesignationRepository designationRepository)
    {
        this.designationRepository = designationRepository;
    }

    public async Task<List<DesignationDto>> GetAllAsync()
    {
        var jobPositions = await designationRepository.GetAllAsync();

        return jobPositions.Adapt<List<DesignationDto>>();
    }

    public async Task<DesignationDto?> GetByIdAsync(Guid id)
    {
        var jobPosition = await designationRepository.GetByIdAsync(id);

        return jobPosition?.Adapt<DesignationDto>();
    }

    public async Task<DesignationDto> CreateAsync(CreateDesignationDto dto)
    {
        var jobPosition = dto.Adapt<Designation>();

        var createdJobPosition = await designationRepository.CreateAsync(jobPosition);

        return createdJobPosition.Adapt<DesignationDto>();
    }

    public async Task<DesignationDto?> UpdateAsync(Guid id, UpdateDesignationDto dto)
    {
        var jobPosition = dto.Adapt<Designation>();
        jobPosition.Id = id;

        var updatedJobPosition = await designationRepository.UpdateAsync(jobPosition);

        return updatedJobPosition?.Adapt<DesignationDto>();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await designationRepository.DeleteAsync(id);
    }
}