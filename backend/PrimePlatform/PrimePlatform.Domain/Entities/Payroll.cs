using PrimePlatform.Domain.Common;

namespace PrimePlatform.Domain.Entities;

public class Payroll : BaseEntity
{
    public Guid EmployeeId { get; set; }

    public DateTime PayPeriodStart { get; set; }

    public DateTime PayPeriodEnd { get; set; }

    public decimal BasicSalary { get; set; }

    public decimal Bonus { get; set; }

    public decimal Deductions { get; set; }

    public decimal NetSalary { get; set; }

    public DateTime GeneratedOn { get; set; } = DateTime.UtcNow;

    public Employee Employee { get; set; } = null!;
}