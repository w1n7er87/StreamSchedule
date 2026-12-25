using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands.Actions;

public sealed class SimpleReplace : Action
{
    public override string Token => "/";
    
    public override string Do(string content, UniversalMessageInfo message)
    {
        string? replacement = message.Content.Split(" ").FirstOrDefault();
        if (string.IsNullOrEmpty(replacement)) replacement = content;
        return replacement;
    }
}
