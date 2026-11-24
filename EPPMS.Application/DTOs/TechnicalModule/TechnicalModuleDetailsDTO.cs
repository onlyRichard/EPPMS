using System;

namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleDetailsDTO
    {
        public string ApplicationId { get; set; }
        public string TechModuleId { get; set; } = string.Empty;
        public string TechModule { get; set; } = string.Empty;
        public string TechnologyAreaId { get; set; } = string.Empty;
        public string TechnologyArea { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        //public string Reason { get; set; } = string.Empty;
        public string PriorityId { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string PlannedStart { get; set; } = string.Empty;
        public string TargetCompletion { get; set; } = string.Empty;
        public string ActualStart { get; set; } = string.Empty;
        public string ActualCompletion { get; set; } = string.Empty;
        public string ActualEffort { get; set; } = string.Empty;
        public string ApproveBy { get; set; } = string.Empty;
        public string LatestUpdate { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedDateTime { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string UpdatedDateTime { get; set; } = string.Empty;
        public string IsActive { get; set; } = string.Empty;
        public string ApprovalStatusId { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
    }
}