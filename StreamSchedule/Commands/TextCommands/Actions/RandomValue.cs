using StreamSchedule.Data;

namespace StreamSchedule.Commands.TextCommands.Actions;

public sealed class RandomValue : Action
{
    public override string Token => "r";
    public override string Do(string content, UniversalMessageInfo message)
    {
        string[] split = content.Split("-");
        int from = 1;
        int to = 101;
        
        if (split.Length == 1)
        {
            to = int.TryParse(split[0], out int tt) ? tt : 101;
        }
        else
        {
            from = int.TryParse(split[0], out int ff) ? ff : 1;
            to = int.TryParse(split[1], out int tt) ? tt : 101;
        }
        return Random.Shared.Next(from, int.Clamp(to, from, int.MaxValue - 1)).ToString();
    }
}
