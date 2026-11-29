using System;

using System;
using System.ComponentModel.DataAnnotations;

namespace EPPMS.Application.DTOs.Feature;

public class FeatureUpdateDTO
{
    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "A valid feature ID is required.")]
    public string FeatureId { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "Select a valid option.")]
    public string AppId { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "Select a valid option.")]
    public string RequestTypeId { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(32)]
    public string? RequestedBy { get; set; }

    [StringLength(200)]
    public string? CommunicatedBy { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DateRaised { get; set; }

    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "Select a valid option.")]
    public string PriorityId { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "Select a valid option.")]
    public string ApprovalStatusId { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[1-9][0-9]*$",
        ErrorMessage = "Select a valid option.")]
    public string StatusId { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? TargetRelease { get; set; }
    public string? LinksNotes { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}