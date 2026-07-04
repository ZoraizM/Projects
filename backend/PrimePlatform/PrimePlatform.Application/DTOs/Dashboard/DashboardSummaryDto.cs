namespace PrimePlatform.Application.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalEmployees { get; set; }

    public int TotalDepartments { get; set; }

    public int PendingLeaveRequests { get; set; }

    public int ApprovedLeaveRequests { get; set; }

    public decimal TotalLoggedHours { get; set; }
}