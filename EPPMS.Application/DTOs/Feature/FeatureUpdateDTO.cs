using System;

namespace EPPMS.Application.DTOs.Feature
{
    public class FeatureUpdateDTO
    {
        public string FeatureId { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string RequestTypeId { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RequestedBy { get; set; } = string.Empty;
        public string DateRaised { get; set; } = string.Empty;
        public string ? BusinessNeed { get; set; } 
        public string ? ExpectedValue { get; set; }
        public string PriorityId { get; set; } = string.Empty;
        public string ? UsersImpacted { get; set; }
        public string ? InitialTechAssessment { get; set; } 
        //public string ComplexityId { get; set; } = string.Empty;
        //public string ApproxEffort { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string TargetRelease { get; set; } = string.Empty;
        public string ? LinksNotes { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public string ApprovalStatus { get; set; } = string.Empty;
        public string ? ApproveBy { get; set; } 
        public string ApprovalStatusId { get; set; } = string.Empty;
    }
}