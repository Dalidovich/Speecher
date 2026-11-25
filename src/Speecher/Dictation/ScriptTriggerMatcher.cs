using System.Text.RegularExpressions;
using Speecher.App;
using Speecher.Configuration;

namespace Speecher.Dictation;

public sealed record ScriptMatch(ScriptRule Rule, Match Match, string? BreakWord);

public sealed class ScriptTriggerMatcher
{
    private readonly List<(Regex Regex, ScriptRule Rule)> rules = [];
    private readonly List<Regex> breakWords = [];

    public ScriptTriggerMatcher(ScriptTriggerSettings settings)
    {
        if (!settings.Enabled)
        {
            return;
        }

        foreach (var rule in settings.Rules)
        {
            rules.Add((rule.CreateRegex(), rule));
        }

        foreach (var breakWord in settings.BreakWords)
        {
            breakWords.Add(ScriptRule.CreateRegex(breakWord));
        }
    }

    public ScriptMatch? Match(string text)
    {
        foreach (var (regex, rule) in rules)
        {
            try
            {
                var match = regex.Match(text);
                if (match.Success)
                {
                    return new ScriptMatch(rule, match, FindBreakWord(text));
                }
            }
            catch (RegexMatchTimeoutException)
            {
                ConsoleLog.Warning($"Script trigger pattern timed out: {rule.Pattern}");
            }
        }

        return null;
    }

    private string? FindBreakWord(string text)
    {
        foreach (var regex in breakWords)
        {
            try
            {
                var match = regex.Match(text);
                if (match.Success)
                {
                    return match.Value;
                }
            }
            catch (RegexMatchTimeoutException)
            {
                ConsoleLog.Warning($"Break word pattern timed out: {regex}");
            }
        }

        return null;
    }
}
