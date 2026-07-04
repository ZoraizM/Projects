using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Application.Interfaces.Repositories;

public interface IAttendanceRepository
{
    Task<List<Attendance>> GetAllAsync();

    Task<Attendance?> GetByIdAsync(Guid id);

    Task<List<Attendance>> GetByEmployeeIdAsync(Guid employeeId);

    Task<Attendance?> GetTodayByEmployeeIdAsync(Guid employeeId);

    Task<Attendance> CreateAsync(Attendance attendance);

    Task<Attendance?> UpdateAsync(Attendance attendance);
}