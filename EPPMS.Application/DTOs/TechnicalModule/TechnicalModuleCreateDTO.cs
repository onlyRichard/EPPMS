using System;
using System.Collections.Generic;
using System.Text;


using System.ComponentModel.DataAnnotations;

namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleCreateDTO
    {
        [Required(ErrorMessage = "Technical Module Title is required.")]
        [StringLength(200)]
        public string TechModule { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Application is required.")]
        public int ApplicationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Select a valid Technology Area.")]
        public int? TechnologyAreaId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Priority is required.")]
        public int PriorityId { get; set; }

        public string? ApproveBy { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Status is required.")]
        public int StatusId { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TargetStartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActualStart { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TargetCompletion { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActualCompletion { get; set; }

        public string? Notes { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
    }
}

