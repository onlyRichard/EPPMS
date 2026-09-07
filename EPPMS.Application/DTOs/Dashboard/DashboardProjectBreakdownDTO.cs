using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardProjectBreakdownDTO
    {
        public Guid ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public DashboardApplicationTotalDTO Applications { get; set; } = new();
        public DashboardStatusTotalDTO FeaturesEpics { get; set; } = new();
        public DashboardStatusTotalDTO TechnicalModules { get; set; } = new();
        public DashboardStatusTotalDTO Tasks { get; set; } = new();
        public DashboardBugStatusDTO BugsEnhancements { get; set; } = new();
        public int TotalItems { get; set; }
    }
}
