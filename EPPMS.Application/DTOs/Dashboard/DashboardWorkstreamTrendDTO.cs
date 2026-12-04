using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Dashboard
{
    public sealed class DashboardWorkstreamTrendDTO
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public DateTime MonthStart { get; set; }
        public int? AppId { get; set; }
        public int FeaturesEpicsCompleted { get; set; }
        public int TechnicalModulesCompleted { get; set; }
        public int TasksCompleted { get; set; }
        public int BugsEnhancementsCompleted { get; set; }
        public int MonthlyTasksCompleted { get; set; }
        public int MonthlyBugsCompleted { get; set; }
        public int MonthlyBackendCorrectionsCompleted { get; set; }
        public int TotalCompletedItems { get; set; }
        public int ValidCompletionDates { get; set; }
        public int MissingCompletionDates { get; set; }
        public int FutureCompletionDates { get; set; }
    }
}
