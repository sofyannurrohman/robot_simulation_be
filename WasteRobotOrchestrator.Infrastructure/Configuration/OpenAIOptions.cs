namespace WasteRobotOrchestrator.Infrastructure.Configuration
{
    public class OpenAIOptions
    {
        public const string SectionName = "OpenAI";
        
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gpt-4o-mini";
        public int MaxTokens { get; set; } = 200;
        public double Temperature { get; set; } = 0.1;
    }
}