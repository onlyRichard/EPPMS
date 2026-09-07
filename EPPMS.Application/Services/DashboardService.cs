using EPPMS.Application.DTOs.Dashboard;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Application.Interfaces.Services;

namespace EPPMS.Application.Services
{
    public sealed class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            ArgumentNullException.ThrowIfNull(dashboardRepository);
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardDTO> GetDashboardAsync(CancellationToken cancellationToken)
        {
            return await _dashboardRepository.GetDashboardAsync(cancellationToken);
        }
    }
}