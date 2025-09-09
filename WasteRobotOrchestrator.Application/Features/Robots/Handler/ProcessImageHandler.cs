using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using WasteRobotOrchestrator.Domain.Interfaces.Services;
using WasteRobotOrchestrator.Domain.ValueObjects;

namespace WasteRobotOrchestrator.Application.Features.RobotOperations.ProcessImage
{
    public class ProcessImageCommandHandler : IRequestHandler<ProcessImageCommand, ProcessImageResponse>
    {
        private readonly IImageClassificationService _classificationService;
        private readonly IActionSequenceService _actionSequenceService;
        private readonly ILogger<ProcessImageCommandHandler> _logger;

        public ProcessImageCommandHandler(
            IImageClassificationService classificationService,
            IActionSequenceService actionSequenceService,
            ILogger<ProcessImageCommandHandler> logger)
        {
            _classificationService = classificationService;
            _actionSequenceService = actionSequenceService;
            _logger = logger;
        }

        public async Task<ProcessImageResponse> Handle(ProcessImageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Processing image: {ImageName}", request.ImageName);

                var classification = await _classificationService.ClassifyImageAsync(request.ImageBase64);

                // Log detailed classification info
                _logger.LogInformation(
                    "Classification result: {Label} with {Confidence:P2} confidence, ROS Command: {RosCommand}",
                    classification.Label, classification.Confidence, classification.RosCommand);

                if (classification.Confidence < 0.1)
                {
                    return CreateErrorResponse("Classification confidence too low");
                }

                var actionSequence = await _actionSequenceService.GenerateActionSequenceAsync(
                    classification.Label,
                    classification.Confidence,
                    request.Description,
                    request.RobotId
                );

                return CreateSuccessResponse(classification, actionSequence);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing image");
                return CreateErrorResponse($"Error: {ex.Message}");
            }
        }

        private ProcessImageResponse CreateSuccessResponse(ClassificationResult classification, ActionSequence actionSequence)
        {
            return new ProcessImageResponse(
       classification.Label ?? "unknown",
       classification.Confidence,
       actionSequence.Actions,
       actionSequence.PrimaryAction,
       true,
       $"Multi-step action sequence generated. ROS Command: {classification.RosCommand}",
       classification.RosCommand); // Pass the ROS command
        }

        private ProcessImageResponse CreateErrorResponse(string message)
        {
            return new ProcessImageResponse(
        "unknown",
        0.0,
        new List<string> { "move_to_unknown_bin" },
        "move_to_unknown_bin",
        false,
        message,
        "move_to_unknown_bin");

        }
    }
}