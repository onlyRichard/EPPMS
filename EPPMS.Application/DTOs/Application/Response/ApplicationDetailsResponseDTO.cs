using System;

namespace EPPMS.Application.DTOs.Application.Response
{
    public sealed class ApplicationDetailsResponseDTO
    {
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string Purpose { get; set; } = string.Empty;
        public string TechDetails { get; set; } = string.Empty;
        public string ProductionUrl { get; set; } = string.Empty;
        public string CurrentHealthId { get; set; } = string.Empty;
        public string CurrentHealth { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedDateTime { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public string UpdatedDateTime { get; set; } = string.Empty;
        public string IsActive { get; set; } = string.Empty;
    }
}