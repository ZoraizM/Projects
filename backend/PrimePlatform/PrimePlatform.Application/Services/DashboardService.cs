using PrimePlatform.Application.DTOs.Dashboard;
using PrimePlatform.Application.Interfaces.Repositories;
using PrimePlatform.Application.Interfaces.Services;

namespace PrimePlatform.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        this.dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return await dashboardRepository.GetSummaryAsync();
    }
}