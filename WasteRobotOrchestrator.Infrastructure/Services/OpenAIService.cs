using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WasteRobotOrchestrator.Infrastructure.Configuration;

namespace WasteRobotOrchestrator.Infrastructure.Services
{
    public interface IOpenAIService
    {
        Task<string?> GenerateCompletionAsync(string prompt);
    }
        public class OpenAIService : IOpenAIService
        {
            private readonly HttpClient _httpClient;
            private readonly ILogger<OpenAIService> _logger;
            private readonly OpenAIOptions _options;

            public OpenAIService(
                HttpClient httpClient,
                IOptions<OpenAIOptions> options,
                ILogger<OpenAIService> logger)
            {
                _httpClient = httpClient;
                _logger = logger;
                _options = options.Value;
            }

            public async Task<string?> GenerateCompletionAsync(string prompt)
            {
                try
                {
                    _logger.LogInformation("Calling OpenAI API with model: {Model}", _options.Model);

                    var requestBody = new
                    {
                        model = _options.Model,
                        messages = new[]
                        {
                        new { role = "system", content = "You are a robotic command generator for waste management." },
                        new { role = "user", content = prompt }
                    },
                        max_tokens = _options.MaxTokens,
                        temperature = _options.Temperature
                    };

                    var jsonContent = JsonSerializer.Serialize(requestBody);

                    var response = await _httpClient.PostAsync("chat/completions",
                        new StringContent(jsonContent, Encoding.UTF8, "application/json"));

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError("OpenAI API Error: {StatusCode}, Content: {ErrorContent}",
                            response.StatusCode, errorContent);
                        return null;
                    }

                    var content = await response.Content.ReadAsStringAsync();

                    // Simple parsing without complex models
                    using JsonDocument doc = JsonDocument.Parse(content);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                    {
                        var firstChoice = choices[0];
                        if (firstChoice.TryGetProperty("message", out var message) &&
                            message.TryGetProperty("content", out var contentElement))
                        {
                            var messageContent = contentElement.GetString();
                            _logger.LogInformation("OpenAI response received: {MessageContent}", messageContent);
                            return messageContent;
                        }
                    }

                    _logger.LogWarning("Could not extract content from OpenAI response");
                    return null;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "OpenAI API Exception");
                    return null;
                }
            }


            // Move the response classes inside the OpenAIService class
            private record OpenAIResponse(
                string Id,
                string Object,
                long Created,
                string Model,
                List<OpenAIChoice> Choices,
                OpenAIUsage Usage);

            private record OpenAIChoice(
                int Index,
                OpenAIMessage Message,
                object? Logprobs,
                string? FinishReason);

            private record OpenAIMessage(
                string Role,
                string Content,
                object? Refusal,
                object[]? Annotations);

            private record OpenAIUsage(
                int PromptTokens,
                int CompletionTokens,
                int TotalTokens,
                PromptTokensDetails? PromptTokensDetails,
                CompletionTokensDetails? CompletionTokensDetails);

            private record PromptTokensDetails(
                int CachedTokens,
                int AudioTokens);

            private record CompletionTokensDetails(
                int ReasoningTokens,
                int AudioTokens,
                int AcceptedPredictionTokens,
                int RejectedPredictionTokens);

            // Model for the LLM response content
            private record LLMActionResponse(List<string> Actions);
        }
    }