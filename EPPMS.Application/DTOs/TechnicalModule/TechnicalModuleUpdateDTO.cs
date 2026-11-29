using System;


using System.ComponentModel.DataAnnotations;

namespace EPPMS.Application.DTOs.TechnicalModule
{
    public class TechnicalModuleUpdateDTO
    {
        [Required(ErrorMessage = "Technical Module ID is required.")]
        [RegularExpression(@"^[1-9][0-9]*$", ErrorMessage = "Invalid Technical Module ID.")]
        public string TechModuleId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Technical Module Title is required.")]
        [StringLength(200)]
        public string TechModule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Application is required.")]
        [RegularExpression(@"^[1-9][0-9]*$", ErrorMessage = "Select a valid Application.")]
        public string ApplicationId { get; set; } = string.Empty;

        [RegularExpression(@"^[1-9][0-9]*$", ErrorMessage = "Select a valid Technology Area.")]
        public string? TechnologyAreaId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required.")]
        [RegularExpression(@"^[1-9][0-9]*$", ErrorMessage = "Select a valid Priority.")]
        public string PriorityId { get; set; } = string.Empty;

        public string? ApproveBy { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression(@"^[1-9][0-9]*$", ErrorMessage = "Select a valid Status.")]
        public string StatusId { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? TargetStartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActualStart { get; set; }

        [DataType(DataType.Date)]
        public DateTime? TargetCompletion { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ActualCompletion { get; set; }

        public string? Notes { get; set; }

        public string UpdatedBy { get; set; } = string.Empty;
    }
}
