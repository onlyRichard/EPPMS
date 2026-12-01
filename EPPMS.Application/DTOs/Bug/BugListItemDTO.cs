namespace EPPMS.Application.DTOs.Bug
{
    public class BugListItemDTO
    {
        public string BugId { get; set; } = string.Empty;
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string BugTypeId { get; set; } = string.Empty;
        public string BugType { get; set; } = string.Empty;
        public string BugTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}