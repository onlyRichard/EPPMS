using EPPMS.Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<DashboardDTO> GetDashboardAsync(CancellationToken cancellationToken);
    }
}
