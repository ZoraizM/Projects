namespace PrimePlatform.Application.DTOs.Payroll;

public class GeneratePayrollDto
{
    public Guid EmployeeId { get; set; }

    public DateTime PayPeriodStart { get; set; }

    public DateTime PayPeriodEnd { get; set; }

    public decimal Bonus { get; set; }

    public decimal Deductions { get; set; }
}