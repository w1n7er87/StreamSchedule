using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands.Actions;

public sealed class RandomChatter : Action
{
    public override string Token => "c";
    public override string Do(string content, UniversalMessageInfo message)
    {
        string? replacement = message.Content.Split(" ").FirstOrDefault();
        if (!string.IsNullOrEmpty(replacement)) return replacement;
        return BotCore.MessageCache.Random()?.Username ?? message.Sender.Username!;
    }
}
