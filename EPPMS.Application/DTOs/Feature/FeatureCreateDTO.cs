using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EPPMS.Application.DTOs.Feature
{
    public class FeatureCreateDTO
    {        
        public int FeatureId { get; set; }
        [Required(ErrorMessage = "The application is required.")]
        public int AppId { get; set; }
        [Required(ErrorMessage = "The title is required.")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "The request type is required.")]
        public int RequestTypeId { get; set; }
        [Required(ErrorMessage = "The description is required.")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "The requested by is required.")]
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime? DateRaised { get; set; }
        [Required(ErrorMessage = "The priority is required.")]
        public int PriorityId { get; set; }
        public int UsersImpacted { get; set; }
        public string InitialTechAssessment { get; set; } = string.Empty;
        [Required(ErrorMessage = "The approval status is required.")]
        public int ApprovalStatusId { get; set; }
        public string?ApprovedBy { get; set; }
        [Required(ErrorMessage = "The status is required.")]
        public int StatusId { get; set; }
        public DateTime? TargetRelease { get; set; }
        public string? LinksNotes { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
