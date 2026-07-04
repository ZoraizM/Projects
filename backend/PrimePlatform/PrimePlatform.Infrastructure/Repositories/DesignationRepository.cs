using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Infrastructure.Data;

namespace PrimePlatform.Infrastructure.Repositories;

public class DesignationRepository : IDesignationRepository
{
    private readonly PrimeContext context;

    public DesignationRepository(PrimeContext context)
    {
        this.context = context;
    }

    public async Task<List<Designation>> GetAllAsync()
    {
        return await context.Designations
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Designation?> GetByIdAsync(Guid id)
    {
        return await context.Designations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Designation> CreateAsync(Designation jobPosition)
    {
        context.Designations.Add(jobPosition);
        await context.SaveChangesAsync();

        return jobPosition;
    }

    public async Task<Designation?> UpdateAsync(Designation jobPosition)
    {
        var existingJobPosition = await context.Designations.FindAsync(jobPosition.Id);

        if (existingJobPosition == null)
            return null;

        existingJobPosition.Title = jobPosition.Title;
        existingJobPosition.Description = jobPosition.Description;
        existingJobPosition.UpdatedOn = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return existingJobPosition;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var jobPosition = await context.Designations.FindAsync(id);

        if (jobPosition == null)
            return false;

        context.Designations.Remove(jobPosition);
        await context.SaveChangesAsync();

        return true;
    }
}