using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.DTOs.Task
{
    public class TaskUpdateDetailsDTO
    {
        public string ? TaskId { get; set; }
        public string ? FeatureId { get; set; }
        public string ? TechModuleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int PriorityId { get; set; }
        public int StatusId { get; set; }
        public string EstimatedStartDate { get; set; }
        public string EstimatedEndDate { get; set; }
        public string ActualStartDate { get; set; }
        public string ActualEndDate { get; set; }
        public string? LatestUpdate { get; set; }
        public string? Notes { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
        public string ? AssignTo { get; set; }
        public string AppId { get; set; }
    }
}
