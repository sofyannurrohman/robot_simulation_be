using System;
using WasteRobotOrchestrator.Domain.Common;

namespace WasteRobotOrchestrator.Domain.Entities
{
    public class RobotImage : EntityBase
    {
        public string ImageBase64 { get; private set; }
        public string ImageName { get; private set; }
        public string? Description { get; private set; }
        public string RobotId { get; private set; }
        
        private RobotImage() { } // For EF Core
        
        public RobotImage(string imageBase64, string imageName, string? description, string robotId)
        {
            ImageBase64 = imageBase64 ?? throw new ArgumentNullException(nameof(imageBase64));
            ImageName = imageName ?? throw new ArgumentNullException(nameof(imageName));
            Description = description;
            RobotId = robotId ?? throw new ArgumentNullException(nameof(robotId));
        }
    }
}