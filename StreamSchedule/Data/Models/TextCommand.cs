using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using StreamSchedule.Commands;
using StreamSchedule.Commands.TextCommands;

namespace StreamSchedule.Data.Models;

[PrimaryKey(nameof(Name))]
internal class TextCommand : ICommand
{
    public string Name { get; set; }
    public string Content { get; set; }
    public Privileges Privileges { get; set; }

    [Column("Aliases")] public List<string>? StoredAliases { get; set; }

    [NotMapped]
    public List<string> Aliases
    {
        get
        {
            if (StoredAliases is not null) return StoredAliases;
            StoredAliases = new();
            return StoredAliases;
        }
        set => StoredAliases = value;
    }

    [NotMapped] public string Call => Name;
    [NotMapped] public string Help => "simple text command Aloo ";
    [NotMapped] public TimeSpan Cooldown => TimeSpan.FromSeconds((int)Cooldowns.Long);
    [NotMapped] public Dictionary<int, Cooldown> PersonalCooldowns { get; } = [];
    [NotMapped] public string[]? Arguments => null;

    public Task<CommandResult> Handle(UniversalMessageInfo message) => TextCommandHandler.Handle(message, Content);
}
