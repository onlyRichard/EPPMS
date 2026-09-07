using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardTotalsDTO
    {
        public DashboardApplicationTotalDTO Applications { get; set; } = new();
        public DashboardStatusTotalDTO FeaturesEpics { get; set; } = new();
        public DashboardStatusTotalDTO TechnicalModules { get; set; } = new();
        public DashboardStatusTotalDTO Tasks { get; set; } = new();
        public DashboardBugTotalDTO BugsEnhancements { get; set; } = new();
    }
}
