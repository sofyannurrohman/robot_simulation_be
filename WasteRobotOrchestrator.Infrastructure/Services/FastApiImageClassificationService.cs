using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using WasteRobotOrchestrator.Domain.Interfaces.Services;
using WasteRobotOrchestrator.Domain.ValueObjects;

namespace WasteRobotOrchestrator.Infrastructure.Services
{
    public class FastApiImageClassificationService : IImageClassificationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FastApiImageClassificationService> _logger;

        public FastApiImageClassificationService(
            HttpClient httpClient,
            ILogger<FastApiImageClassificationService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            // Validate HttpClient configuration
            if (_httpClient.BaseAddress == null)
            {
                throw new InvalidOperationException("HttpClient BaseAddress is not configured");
            }
        }

        public async Task<ClassificationResult> ClassifyImageAsync(string imageBase64)
        {
            try
            {
                // Use the ROS-compatible endpoint
                var request = new
                {
                    imageBase64,
                    imageName = "robot_image.jpg",
                    description = "Waste item captured by robot",
                    robotId = "waste_robot_001"
                };

                var jsonContent = JsonSerializer.Serialize(request);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("robot/process-image", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("FastAPI Response: {Response}", responseContent);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<FastApiRosResponse>(responseContent, options);

                if (result == null)
                {
                    _logger.LogWarning("FastAPI returned null response");
                    return ClassificationResult.CreateFallback();
                }

                return new ClassificationResult(
                    result.Classification ?? "unknown",
                    result.Confidence,
                    result.Command ?? "move_to_unknown_bin",
                    DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling FastAPI");
                return ClassificationResult.CreateFallback();
            }
        }
        private List<string> ParseRosCommands(string rosCommand)
{
    var commands = new List<string>();
    
    if (string.IsNullOrEmpty(rosCommand))
        return commands;

    // Extract ROS commands from the RAG response
    var lines = rosCommand.Split('\n');
    foreach (var line in lines)
    {
        if (line.Contains("publish("))
        {
            // Extract the command inside publish()
            var start = line.IndexOf("publish(") + 8;
            var end = line.IndexOf(")", start);
            if (end > start)
            {
                var command = line.Substring(start, end - start).Trim();
                commands.Add(command);
            }
        }
    }
    
    return commands;
}
        // New method to get debug information
        public async Task<ClassificationDebugInfo> GetDebugInfoAsync(string imageBase64)
        {
            try
            {
                var imageBytes = Convert.FromBase64String(imageBase64);
                using var formContent = new MultipartFormDataContent();
                formContent.Add(new ByteArrayContent(imageBytes), "file", "debug_image.jpg");

                var response = await _httpClient.PostAsync("classify-debug", formContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<ClassificationDebugInfo>(responseContent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting debug info from FastAPI");
                return null;
            }
        }

        // Response models for the new FastAPI endpoints
        private record FastApiRosResponse(
            string Classification,
            double Confidence,
            string Command,
            bool Success,
            string Message);

        public record ClassificationDebugInfo(
            List<PredictionInfo> TopPredictions,
            double ConfidenceThreshold,
            ImageSize ImageSize);

        public record PredictionInfo(string Label, double Confidence, int Index);
        public record ImageSize(int Width, int Height);

        private record FastApiResponse(
            string Label,
            double Confidence,
            string RosCommand,
            DateTime ClassifiedAt);
    }
}