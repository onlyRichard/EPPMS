using System;

namespace EPPMS.Application.DTOs.Task
{
    public class TaskUpdateDTO
    {
        public int TaskId { get; set; }
        public int StatusId { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string UpdatedBy { get; set; } = string.Empty;
    }
}