using System;

namespace EPPMS.Application.DTOs.Application.Response
{
    public sealed class ApplicationDetailsResponseDTO
    {
        public string AppId { get; set; } = string.Empty;
        public string ApplicationModule { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TechDetails { get; set; } = string.Empty;
        public string ProductionUrl { get; set; } = string.Empty;
        public string CurrentHealthId { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}