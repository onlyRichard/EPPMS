using System;

namespace EPPMS.Application.DTOs.Task
{
    public class TaskUpdateDetailsDTO
    {
        public int TaskId { get; set; }
        public int? FeatureId { get; set; }
        public int? TechModuleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public string? AssignTo { get; set; }
        public DateTime? EstimatedStartDate { get; set; }
        public DateTime? EstimatedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string? Notes { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public int AppId { get; set; }
        public bool? IsManualBackendCorrection { get; set; }
    }
}