using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands.Actions;

public sealed class Username : Action
{
    public override string Token => "@";
    public override string Do(string content, UniversalMessageInfo message)
    {
        return message.Sender.Username ?? content;
    }
}
