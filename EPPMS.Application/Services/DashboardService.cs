using EPPMS.Application.DTOs.Dashboard;
using EPPMS.Application.Exceptions;
using EPPMS.Application.Interfaces.Repositories;
using EPPMS.Application.Interfaces.Services;

namespace EPPMS.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardDTO> GetDashboardAsync(CancellationToken cancellationToken)
        {
            var dashboard = await _dashboardRepository.GetDashboardAsync(cancellationToken);
            if (dashboard is null)
            {
                throw new NotFoundException("Dashboard data was not found.");
            }
            return dashboard;
        }
    }
}