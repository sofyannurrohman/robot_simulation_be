using System;
using System.Collections.Generic;
using WasteRobotOrchestrator.Domain.Common;

namespace WasteRobotOrchestrator.Domain.Entities
{
    public class RobotOperation : EntityBase
    {
        public string RobotId { get; private set; }
        public string ImageName { get; private set; }
        public string Description { get; private set; }
        public string Classification { get; private set; }
        public double Confidence { get; private set; }
        public List<string> ActionSequence { get; private set; }
        public string PrimaryAction { get; private set; }
        public bool Success { get; private set; }
        public string Message { get; private set; }
        public DateTime StartedAt { get; private set; }
        public DateTime CompletedAt { get; private set; }
        public TimeSpan Duration => CompletedAt - StartedAt;

        private RobotOperation() { } // For EF Core

        public RobotOperation(
            string robotId,
            string imageName,
            string description,
            string classification,
            double confidence,
            List<string> actionSequence,
            string primaryAction,
            bool success,
            string message,
            DateTime startedAt)
        {
            RobotId = robotId;
            ImageName = imageName;
            Description = description;
            Classification = classification;
            Confidence = confidence;
            ActionSequence = actionSequence;
            PrimaryAction = primaryAction;
            Success = success;
            Message = message;
            StartedAt = startedAt;
            CompletedAt = DateTime.UtcNow;
        }

        public void UpdateCompletion(bool success, string message)
        {
            Success = success;
            Message = message;
            CompletedAt = DateTime.UtcNow;
        }
    }
}