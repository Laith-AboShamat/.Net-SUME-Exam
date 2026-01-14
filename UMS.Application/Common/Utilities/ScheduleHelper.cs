using System.Collections.Generic;
using System.Linq;

namespace UMS.Application.Common.Utilities;

public static class ScheduleHelper
{
    private static readonly char[] DaySeparators = [','];

    public static string NormalizeDays(string days)
    {
        var parsed = ParseDays(days);
        var ordered = parsed
            .Select(d => d.Trim())
            .Where(d => !string.IsNullOrWhiteSpace(d))
            .Select(NormalizeSingleDay)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(d => d, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return string.Join(", ", ordered);
    }

    public static IReadOnlyCollection<string> ParseDays(string days)
    {
        return days
            .Split(DaySeparators, StringSplitOptions.RemoveEmptyEntries)
            .Select(part => NormalizeSingleDay(part))
            .ToArray();
    }

    private static string NormalizeSingleDay(string value)
    {
        var trimmed = value.Trim();
        return string.IsNullOrEmpty(trimmed)
            ? string.Empty
            : char.ToUpperInvariant(trimmed[0]) + trimmed[1..].ToLowerInvariant();
    }

    public static bool HasTimeOverlap(TimeSpan firstStart, TimeSpan firstEnd, TimeSpan secondStart, TimeSpan secondEnd)
    {
        return firstStart < secondEnd && secondStart < firstEnd;
    }

    public static bool SharesAnyDay(IReadOnlyCollection<string> firstDays, IReadOnlyCollection<string> secondDays)
    {
        return firstDays.Any(d => secondDays.Contains(d, StringComparer.OrdinalIgnoreCase));
    }

    public static string FormatTime(TimeSpan time) => time.ToString(@"hh\:mm");
}
