
namespace WasteRobotOrchestrator.Domain.ValueObjects
{
    public record ActionSequence(List<string> Actions)
    {
        public string PrimaryAction => Actions?.FirstOrDefault() ?? "move_to_unknown_bin";

        public static ActionSequence CreateFallback() =>
            new ActionSequence(new List<string> { "move_to_unknown_bin", "move_to_home" });
    }
}