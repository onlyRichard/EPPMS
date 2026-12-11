namespace EPPMS.Application.DTOs.Task
{
    public class TaskDetailsDTO
    {
        public string TaskId { get; set; } = string.Empty;
        public string FeatureId { get; set; } = string.Empty;
        public string FeatureTitle { get; set; } = string.Empty;
        public string TechModuleId { get; set; } = string.Empty;
        public string TechModule { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? PriorityId { get; set; }
        public string Priority { get; set; } = string.Empty;
        public int? StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string AssignTo { get; set; } = string.Empty;
        public string EstimatedStartDate { get; set; } = string.Empty;
        public string EstimatedEndDate { get; set; } = string.Empty;
        public string ActualStartDate { get; set; } = string.Empty;
        public string ActualEndDate { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public bool IsManualBackendCorrection { get; set; }
    }
}