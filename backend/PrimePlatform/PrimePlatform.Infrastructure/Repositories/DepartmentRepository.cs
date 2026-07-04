using Microsoft.EntityFrameworkCore;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Domain.Entities;
using PrimePlatform.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimePlatform.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly PrimeContext context;

        public DepartmentRepository(PrimeContext context)
        {
            this.context = context;
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await context.Departments
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(Guid id)
        {
            return await context.Departments
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Department> CreateAsync(Department department)
        {
            context.Departments.Add(department);
            await context.SaveChangesAsync();

            return department;
        }

        public async Task<Department?> UpdateAsync(Department department)
        {
            var existingDepartment = await context.Departments.FindAsync(department.Id);

            if (existingDepartment == null)
                return null;

            existingDepartment.Name = department.Name;
            existingDepartment.UpdatedOn = DateTime.UtcNow;

            await context.SaveChangesAsync();

            return existingDepartment;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var department = await context.Departments.FindAsync(id);

            if (department == null)
                return false;

            context.Departments.Remove(department);
            await context.SaveChangesAsync();

            return true;
        }
    }
}
