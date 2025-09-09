using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WasteRobotOrchestrator.Domain.Interfaces.Services;
using WasteRobotOrchestrator.Domain.ValueObjects;

namespace WasteRobotOrchestrator.Infrastructure.Services
{
    public class OpenAIActionSequenceService : IActionSequenceService
    {
        private readonly IOpenAIService _openAIService;
        private readonly IPromptBuilderService _promptBuilder;
        private readonly IImageClassificationService _classificationService;
        private readonly ILogger<OpenAIActionSequenceService> _logger;

        public OpenAIActionSequenceService(
            IOpenAIService openAIService,
            IPromptBuilderService promptBuilder,
            IImageClassificationService classificationService,
            ILogger<OpenAIActionSequenceService> logger)
        {
            _openAIService = openAIService;
            _promptBuilder = promptBuilder;
            _classificationService = classificationService;
            _logger = logger;
        }

        public async Task<ActionSequence> GenerateActionSequenceAsync(
            string classification,
            double confidence,
            string description,
            string robotId)
        {
            try
            {
                // Get the ROS command from classification service if available
                string rosCommand = GetFallbackRosCommand(classification);

                var prompt = _promptBuilder.BuildActionSequencePrompt(
       classification, confidence, description, robotId, rosCommand);

                var response = await _openAIService.GenerateCompletionAsync(prompt);

                if (string.IsNullOrEmpty(response))
                {
                    _logger.LogWarning("LLM call returned empty response");
                    return GetIntelligentFallback(classification, confidence, rosCommand);
                }

                var sequence = ParseActionSequence(response);
                if (sequence != null && sequence.Actions.Count > 0)
                {
                    _logger.LogInformation("LLM generated {ActionCount} actions", sequence.Actions.Count);
                    return sequence;
                }

                _logger.LogWarning("LLM parsing failed, using intelligent fallback");
                return GetIntelligentFallback(classification, confidence, rosCommand);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating action sequence, using intelligent fallback");
                return GetIntelligentFallback(classification, confidence, "move_to_unknown_bin");
            }
        }

        private ActionSequence? ParseActionSequence(string llmResponse)
        {
            try
            {
                _logger.LogDebug("Parsing LLM response: {Response}", llmResponse);

                // Clean the response - remove any markdown code blocks
                var cleanedResponse = llmResponse
                    .Replace("```json", "")
                    .Replace("```", "")
                    .Trim();

                // Try to parse as JSON array first (new format)
                try
                {
                    var actionsDirect = JsonSerializer.Deserialize<List<string>>(cleanedResponse);
                    if (actionsDirect != null && actionsDirect.Count > 0)
                    {
                        _logger.LogDebug("Successfully parsed {ActionCount} actions as direct array", actionsDirect.Count);
                        return new ActionSequence(actionsDirect);
                    }
                }
                catch (JsonException)
                {
                    // If parsing as array fails, try parsing as object
                    _logger.LogDebug("Response is not a simple array, trying object format");
                }

                // Try to parse as JSON object with "actions" property (old format)
                try
                {
                    var jsonDocument = JsonDocument.Parse(cleanedResponse);
                    var root = jsonDocument.RootElement;

                    if (root.ValueKind == JsonValueKind.Object &&
                        root.TryGetProperty("actions", out var actionsElement) &&
                        actionsElement.ValueKind == JsonValueKind.Array)
                    {
                        var actions = new List<string>();
                        foreach (var actionElement in actionsElement.EnumerateArray())
                        {
                            if (actionElement.ValueKind == JsonValueKind.String)
                            {
                                actions.Add(actionElement.GetString()!);
                            }
                        }

                        if (actions.Count > 0)
                        {
                            _logger.LogDebug("Successfully parsed {ActionCount} actions from JSON object", actions.Count);
                            return new ActionSequence(actions);
                        }
                    }
                }
                catch (JsonException)
                {
                    // If parsing as object fails, try manual extraction
                    _logger.LogDebug("Response is not a valid JSON object, trying manual extraction");
                }

                // Fallback: if it's not valid JSON, try to extract array manually
                var jsonMatch = Regex.Match(
                    cleanedResponse,
                    @"\[[^\]]*\]",
                    RegexOptions.Singleline
                );

                if (jsonMatch.Success)
                {
                    var jsonArray = jsonMatch.Value;
                    _logger.LogDebug("Extracted JSON array: {JsonArray}", jsonArray);

                    try
                    {
                        var actions = JsonSerializer.Deserialize<List<string>>(jsonArray);
                        if (actions != null && actions.Count > 0)
                        {
                            _logger.LogDebug("Parsed {ActionCount} actions from extracted array", actions.Count);
                            return new ActionSequence(actions);
                        }
                    }
                    catch (JsonException)
                    {
                        _logger.LogWarning("Failed to parse extracted array");
                    }
                }

                _logger.LogWarning("Could not parse as JSON array or object");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Parse error");
                return null;
            }
        }

        private ActionSequence GetIntelligentFallback(string classification, double confidence, string rosCommand)
{
    // Use the RAG command as the primary action
    var actions = new List<string>();
    
    // Add verification for low confidence
    if (confidence < 0.7)
    {
        actions.Add("scan_object");
        actions.Add("confirm_classification");
    }
    
    // Use the specific RAG command instead of generic move_to_bin
    if (rosCommand.Contains("setGripperForce") || rosCommand.Contains("approachItem"))
    {
        // This is a detailed RAG command, use it as a special action
        actions.Add("execute_rag_sequence");
    }
    else
    {
        // Fallback to generic command
        actions.Add(rosCommand);
    }
    
    actions.Add("grasp_object");
    actions.Add("release_object");
    actions.Add("move_to_home");

    return new ActionSequence(actions);
}

        private string GetFallbackRosCommand(string classification)
        {
            // Simple fallback mapping
            var categoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"plastic", "move_to_plastic_bin"},
                {"metal", "move_to_metal_bin"},
                {"glass", "move_to_glass_bin"},
                {"paper", "move_to_paper_bin"},
                {"cardboard", "move_to_cardboard_bin"},
                {"organic", "move_to_organic_bin"},
                {"hazardous", "move_to_hazardous_bin"},
                {"electronic", "move_to_electronic_waste_bin"},
                {"textile", "move_to_textile_bin"},
                {"styrofoam", "move_to_styrofoam_bin"},
                // Add more mappings as needed
            };

            foreach (var (key, value) in categoryMap)
            {
                if (classification.Contains(key, StringComparison.OrdinalIgnoreCase))
                {
                    return value;
                }
            }

            return "move_to_unknown_bin";
        }
    }
}