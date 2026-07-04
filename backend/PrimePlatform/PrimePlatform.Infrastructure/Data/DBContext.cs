using Microsoft.EntityFrameworkCore;
using PrimePlatform.Domain.Entities;

namespace PrimePlatform.Infrastructure.Data
{
    public class PrimeContext : DbContext
    {
        public PrimeContext(DbContextOptions<PrimeContext> options) : base(options) {}

        public DbSet<Employee> Employees { get; set; } = null!;

        public DbSet<Department> Departments { get; set; } = null!;

        public DbSet<EmployeeTimeLog> EmployeeTimeLogs { get; set; } = null!;

        public DbSet<LeaveRequest> LeaveRequests { get; set; } = null!;

        public DbSet<Designation> Designations { get; set; } = null!;

        public DbSet<Attendance> Attendances { get; set; } = null!;

        public DbSet<Payroll> Payrolls { get; set; } = null!;
    }
}
