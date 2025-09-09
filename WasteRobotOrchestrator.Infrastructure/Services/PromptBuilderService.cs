namespace WasteRobotOrchestrator.Infrastructure.Services
{
    public interface IPromptBuilderService
    {
        string BuildActionSequencePrompt(string classification, double confidence, string imageDescription, string robotId, string rosCommand);
    }

    public class PromptBuilderService : IPromptBuilderService
    {
        public string BuildActionSequencePrompt(string classification, double confidence, string imageDescription, string robotId, string rosCommand)
        {
            classification ??= "unknown";
            imageDescription ??= "unknown item";
            robotId ??= "unknown_robot";
            rosCommand ??= "move_to_unknown_bin";

            return $"""
You are an advanced waste management robotic planning system. Create a detailed action sequence for the robot.

CONTEXT:
- Robot: {robotId} (waste classification and disposal robot)
- Item: {imageDescription}
- Classification: {classification}
- Confidence: {confidence:P2}
- ROS Command: {rosCommand}

CAPABILITIES:
- Movement: move_to_[location]_bin, move_to_quarantine, move_to_processing_station
- Manipulation: grasp_object, release_object, secure_grasp, gentle_release
- Sensing: scan_object, inspect_visually, confirm_classification
- Safety: emergency_stop, decontaminate_gripper, request_human_help
- Special: compress_item, separate_materials, clean_area

BIN LOCATIONS:
- plastic_bin, metal_bin, glass_bin, paper_bin, cardboard_bin
- organic_bin, hazardous_bin, electronic_waste_bin, unknown_bin
- recycling_station, quarantine_zone, processing_area

PLANNING GUIDELINES:
1. Always start with verification for low-confidence items
2. Consider safety procedures for hazardous materials
3. Optimize for energy efficiency and time
4. Include error handling and recovery steps
5. For complex items, consider multi-step processing
6. End with returning to home position
7. Consider the ROS command suggestion: {rosCommand}

OUTPUT FORMAT:
Return ONLY a JSON array of action strings. Do not include any other text or markdown.

Example: ["scan_object", "confirm_classification", "move_to_plastic_bin", "grasp_object", "release_object", "move_to_home"]

Generate an optimal action sequence for this scenario:
""";
        }
    }
}