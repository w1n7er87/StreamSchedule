using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands;

public abstract class Action
{
    public abstract string Token { get; }
    public abstract string Do(string content, UniversalMessageInfo message);
}
