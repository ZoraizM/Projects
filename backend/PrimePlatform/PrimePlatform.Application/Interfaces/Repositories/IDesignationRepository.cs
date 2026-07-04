using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Interfaces.Repositories;

public interface IDesignationRepository
{
    Task<List<Designation>> GetAllAsync();
    Task<Designation?> GetByIdAsync(Guid id);
    Task<Designation> CreateAsync(Designation jobPosition);
    Task<Designation?> UpdateAsync(Designation jobPosition);
    Task<bool> DeleteAsync(Guid id);
}