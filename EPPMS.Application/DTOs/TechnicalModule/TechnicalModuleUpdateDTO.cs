using System;

namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleUpdateDTO
    {
        public string TechModuleId { get; set; } = string.Empty;
        public string TechModule { get; set; } = string.Empty;
        public string TechnologyAreaId { get; set; } = string.Empty;
        public string TaskTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        //public string ? Reason { get; set; }
        public string PriorityId { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string ? PlannedStart { get; set; }
        public string ? TargetCompletion { get; set; }
        public string ? ActualStart { get; set; }
        public string ? ActualCompletion { get; set; }
        public string ? ActualEffort { get; set; } 
        //public string ReleaseImpact { get; set; } = string.Empty;
        public string ? LatestUpdate { get; set; } 
        public string ? Notes { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public string ? ApproveBy { get; set; }
        public string ApplicationId { get; set; } = string.Empty;
    }
}