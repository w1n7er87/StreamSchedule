using System.Reflection;
using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands;

internal static class TextCommandHandler
{
    private static readonly Dictionary<string, Action> Actions;
    public static string Tags => string.Join(" ", Actions.Select(t => t.Key));

    static TextCommandHandler()
    {
        Actions = Assembly.GetExecutingAssembly().DefinedTypes.Where(t => t.IsSubclassOf(typeof(Action))).Select(a => (Action)Activator.CreateInstance(a)!).ToDictionary(i =>  i.Token, i => i);
    }
    
    public static Task<CommandResult> Handle(UniversalMessageInfo message, string content)
    {
        List<string> commandTags = content.Split('`', StringSplitOptions.RemoveEmptyEntries).ToList();

        if (commandTags.Count <= 1) return Task.FromResult(new CommandResult(content, false, true));

        for (int i = 0; i < commandTags.Count; i++)
        {
            if (commandTags[i].Length == 0) continue;
            if (Actions.TryGetValue(commandTags[i][0].ToString(), out Action? action))
                commandTags[i] = action.Do(commandTags[i][1 ..], message);
        }
        
        return Task.FromResult(new CommandResult(string.Join(" ", commandTags), false, true));
    }
}
