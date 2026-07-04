using PrimePlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimePlatform.Application.Interfaces.Repositories
{
    public interface IEmployeeTimeLogRepository
    {
        Task<List<EmployeeTimeLog>> GetAllAsync();

        Task<EmployeeTimeLog?> GetByIdAsync(Guid id);

        Task<List<EmployeeTimeLog>> GetByEmployeeIdAsync(Guid employeeId);

        Task<EmployeeTimeLog> CreateAsync(EmployeeTimeLog timeLog);

        Task<EmployeeTimeLog?> UpdateAsync(EmployeeTimeLog timeLog);

        Task<bool> DeleteAsync(Guid id);
    }
}
