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
        List<Range> tags = [];
        int? lastOpeningTag = null;

        for (int i = 0; i < content.Length; i++)
        {
            if (content[i] != '`') continue;

            if (lastOpeningTag is null) { lastOpeningTag = i + 1; }
            else
            {
                tags.Add(lastOpeningTag.Value..i);
                lastOpeningTag = null;
            }
        }

        if (tags.Count == 0) return Task.FromResult(new CommandResult(content, false, true));

        List<string> final = [content[..(tags.First().Start.Value - 1)]];

        if (tags.Count == 1)
        {
            string tagContent = content[tags.First()];
            if (!string.IsNullOrWhiteSpace(tagContent) && Actions.TryGetValue(tagContent[0].ToString(), out Action? action))
                final.Add(action.Do(tagContent[1 ..], message));
        }
        else
        {
            for (int i = 0; i < tags.Count; i++)
            {
                var currentTag = tags[i];

                string tagContent = content[currentTag];

                if (i > 0)
                {
                    var lastTag = tags[i - 1];
                    final.Add(content[(lastTag.End.Value + 1) .. (currentTag.Start.Value - 1)]);
                }

                if (!string.IsNullOrWhiteSpace(tagContent) && Actions.TryGetValue(tagContent[0].ToString(), out Action? action))
                    final.Add(action.Do(tagContent[1 ..], message));
            }
        }

        final.Add(content[(tags.Last().End.Value + 1) ..]);

        return Task.FromResult(new CommandResult(string.Join("", final), false, true));
    }
}
