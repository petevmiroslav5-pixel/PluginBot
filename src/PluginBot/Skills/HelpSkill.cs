using System.Text;
using PluginBot.Interfaces;
using PluginBot.Models;
using PluginBot.Services;
using PluginBot.Skills.Base;

namespace PluginBot.Skills;

/// <summary>
/// Показва всички умения. Няма конструктор без параметри (нуждае се от регистъра),
/// затова SkillLoader го прескача и Program.cs го регистрира ръчно.
/// </summary>
public class HelpSkill : BaseSkill
{
    private readonly SkillRegistry _registry;

    public HelpSkill(SkillRegistry registry)
        : base("Помощ", "Показва какво мога", "помощ", "help", "какво можеш", "умения")
    {
        _registry = registry ?? throw new ArgumentNullException(nameof(registry));
    }

    public override int Priority => 4;

    protected override SkillResult Handle(string input)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Имам {_registry.Count} умения:");

        foreach (ISkill skill in _registry.Skills.OrderBy(s => s.Name))
        {
            sb.AppendLine($"  • {skill}");   // ToString() – всяко умение се описва само

            // Pattern matching: примери имат само уменията, наследили BaseSkill
            if (skill is BaseSkill baseSkill)
                sb.AppendLine($"      напр.: „{string.Join("“, „", baseSkill.GetExamples())}“");
        }

        sb.Append("Команди: /умения, /кой <текст>, /статистика, /история, /запази, /изход");
        return SkillResult.Ok(sb.ToString());
    }

    public override IEnumerable<string> GetExamples() => new[] { "помощ", "какво можеш" };
}
