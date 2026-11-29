using System;


namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleDetailsDTO
    {
        public string TechModuleId { get; set; } = string.Empty;
        public string TechModule { get; set; } = string.Empty;
        public string ApplicationId { get; set; } = string.Empty;
        public string TechnologyAreaId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PriorityId { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string ApproveBy { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string TargetStartDate { get; set; } = string.Empty;
        public string ActualStart { get; set; } = string.Empty;
        public string TargetCompletion { get; set; } = string.Empty;
        public string ActualCompletion { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string UpdatedDateTime { get; set; } = string.Empty;
    }
}
