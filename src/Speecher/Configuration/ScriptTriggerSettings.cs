namespace Speecher.Configuration;

public sealed class ScriptTriggerSettings
{
    public bool Enabled { get; set; }

    public List<ScriptRule> Rules { get; set; } = [];

    public List<string> BreakWords { get; set; } = [];

    public void FillMissingValues()
    {
        BreakWords ??= [];
        BreakWords.RemoveAll(string.IsNullOrWhiteSpace);
        Rules ??= [];
        Rules.RemoveAll(rule => rule is null);
        foreach (var rule in Rules)
        {
            rule.Description ??= string.Empty;
            rule.Pattern ??= string.Empty;
            rule.Path ??= string.Empty;
            rule.Command ??= string.Empty;
        }
    }

    public string? FindInvalidField()
    {
        if (!Enabled)
        {
            return null;
        }

        for (var index = 0; index < BreakWords.Count; index++)
        {
            if (!IsValidRegex(BreakWords[index]))
            {
                return $"{nameof(BreakWords)}[{index}]";
            }
        }

        for (var index = 0; index < Rules.Count; index++)
        {
            var rule = Rules[index];
            var prefix = $"{nameof(Rules)}[{index}]";
            if (!IsValidPattern(rule))
            {
                return $"{prefix}.{nameof(ScriptRule.Pattern)}";
            }

            var hasPath = !string.IsNullOrWhiteSpace(rule.Path);
            var hasCommand = !string.IsNullOrWhiteSpace(rule.Command);
            if (hasPath == hasCommand)
            {
                return $"{prefix}.{nameof(ScriptRule.Path)}/{nameof(ScriptRule.Command)}";
            }

            if (!Enum.IsDefined(rule.Shell))
            {
                return $"{prefix}.{nameof(ScriptRule.Shell)}";
            }
        }

        return null;
    }

    private static bool IsValidPattern(ScriptRule rule) =>
        !string.IsNullOrWhiteSpace(rule.Pattern) && IsValidRegex(rule.Pattern);

    private static bool IsValidRegex(string pattern)
    {
        try
        {
            ScriptRule.CreateRegex(pattern);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
