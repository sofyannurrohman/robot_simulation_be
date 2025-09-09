using System.Collections.Generic;

namespace WasteRobotOrchestrator.Application.Common.DTOs
{
    public class RobotResponse
    {
        public string Classification { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public List<string> ActionSequence { get; set; } = new List<string>();
        public string PrimaryAction { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}