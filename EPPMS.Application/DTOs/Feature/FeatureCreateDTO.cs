using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

using System;
using System.ComponentModel.DataAnnotations;

namespace EPPMS.Application.DTOs.Feature;

public class FeatureCreateDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid option.")]
    public int AppId { get; set; }

    [Required]
    [StringLength(250)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid option.")]
    public int RequestTypeId { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [StringLength(32)]
    public string? RequestedBy { get; set; }

    [StringLength(200)]
    public string? CommunicatedBy { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DateRaised { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid option.")]
    public int PriorityId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid option.")]
    public int ApprovalStatusId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a valid option.")]
    public int StatusId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? TargetRelease { get; set; }
    public string? LinksNotes { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}