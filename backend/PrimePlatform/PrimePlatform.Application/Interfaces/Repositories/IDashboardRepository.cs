using PrimePlatform.Application.DTOs.Dashboard;

namespace PrimePlatform.Application.Interfaces.Repositories;

public interface IDashboardRepository
{
    Task<DashboardSummaryDto> GetSummaryAsync();
}