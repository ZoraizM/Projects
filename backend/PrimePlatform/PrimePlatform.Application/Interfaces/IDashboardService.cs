using PrimePlatform.Application.DTOs.Dashboard;

namespace PrimePlatform.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}