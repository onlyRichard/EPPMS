using System;

namespace EPPMS.Application.DTOs.Feature
{
    public class FeatureDetailsDTO
    {
        public string FeatureId { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string RequestTypeId { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RequestedBy { get; set; } = string.Empty;
        public string DateRaised { get; set; } = string.Empty;
        public string BusinessNeed { get; set; } = string.Empty;
        public string ExpectedValue { get; set; } = string.Empty;
        public string PriorityId { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string UsersImpacted { get; set; } = string.Empty;
        public string InitialTechAssessment { get; set; } = string.Empty;
        public string ApprovalStatusId { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public string ApproxEffort { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string TargetRelease { get; set; } = string.Empty;
        public string LinksNotes { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedDateTime { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string UpdatedDateTime { get; set; } = string.Empty;
        public string IsActive { get; set; } = string.Empty;
        public string ApproveBy { get; set; } = string.Empty;
    }
}