namespace PluginBot.Helpers;

/// <summary>Красиви имена на типове: StatefulSkill`1 → StatefulSkill&lt;List&lt;Reminder&gt;&gt;.</summary>
public static class TypeNames
{
    public static string Friendly(Type type)
    {
        if (!type.IsGenericType)
            return type.Name;

        string name = type.Name[..type.Name.IndexOf('`')];
        string arguments = string.Join(", ", type.GetGenericArguments().Select(Friendly));
        return $"{name}<{arguments}>";
    }
}
