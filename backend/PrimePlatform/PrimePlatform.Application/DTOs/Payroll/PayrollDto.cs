namespace PrimePlatform.Application.DTOs.Payroll;

public class PayrollDto
{
    public Guid Id { get; set; }

    public Guid EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public DateTime PayPeriodStart { get; set; }

    public DateTime PayPeriodEnd { get; set; }

    public decimal BasicSalary { get; set; }

    public decimal Bonus { get; set; }

    public decimal Deductions { get; set; }

    public decimal NetSalary { get; set; }

    public DateTime GeneratedOn { get; set; }
}