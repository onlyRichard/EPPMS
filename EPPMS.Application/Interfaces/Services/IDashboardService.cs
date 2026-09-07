using EPPMS.Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetDashboardAsync(CancellationToken cancellationToken);
    }
}
