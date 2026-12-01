using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardDTO
    {
        public IReadOnlyList<DashboardProjectLookupDTO> Projects { get; set; } = [];
        public DateTime AsOfDate { get; set; }
        public int TotalApplications { get; set; }
        public int TotalFeaturesEpics { get; set; }
        public int TotalTechnicalModules { get; set; }
        public int TotalTasks { get; set; }
        public int TotalBugsEnhancements { get; set; }
        public DashboardStatusDTO OverallStatus { get; set; } = new();
        public IReadOnlyList<DashboardProjectBreakdownDTO> ProjectBreakdown {get; set; } = [];
        public DashboardTotalsDTO Totals { get; set; } = new();
        public int TotalWorkItems { get; set; }
        public List<DashboardWorkstreamTrendDTO> WorkstreamTrends { get; set; } = [];
    }
}
