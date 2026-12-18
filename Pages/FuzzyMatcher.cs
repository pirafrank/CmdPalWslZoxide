using System;

namespace WslZoxideCmdPal.Pages;

internal static class FuzzyMatcher
{
    private const int BaseMatchScore = 10;
    private const int ConsecutiveBonus = 15;
    private const int BoundaryBonus = 20;
    private const int StartOfStringBonus = 25;
    private const int ExactNameBonus = 50;
    private const int GapPenalty = 1;

    /// <summary>
    /// Returns a positive score if all characters in <paramref name="query"/> appear
    /// in order inside <paramref name="target"/>; otherwise returns -1.
    /// </summary>
    public static int Score(ReadOnlySpan<char> query, ReadOnlySpan<char> target)
    {
        if (query.IsEmpty) return 0;
        if (target.IsEmpty || query.Length > target.Length) return -1;

        var score = 0;
        var qIdx = 0;
        var lastMatchIdx = -1;

        for (var tIdx = 0; tIdx < target.Length && qIdx < query.Length; tIdx++)
        {
            if (char.ToLowerInvariant(query[qIdx]) != char.ToLowerInvariant(target[tIdx]))
                continue;

            score += BaseMatchScore;

            if (tIdx == 0)
            {
                score += StartOfStringBonus;
            }
            else if (lastMatchIdx == tIdx - 1)
            {
                score += ConsecutiveBonus;
            }
            else
            {
                if (lastMatchIdx >= 0)
                    score -= (tIdx - lastMatchIdx - 1) * GapPenalty;

                if (IsBoundary(target, tIdx))
                    score += BoundaryBonus;
            }

            lastMatchIdx = tIdx;
            qIdx++;
        }

        if (qIdx != query.Length)
            return -1;

        score -= (target.Length - query.Length) / 4;

        if (query.Equals(target, StringComparison.OrdinalIgnoreCase))
            score += ExactNameBonus;

        return Math.Max(score, 1);
    }

    private static bool IsBoundary(ReadOnlySpan<char> target, int index)
    {
        var prev = target[index - 1];
        var curr = target[index];

        return prev is '/' or '\\' or '-' or '_' or '.' or ' '
            || (char.IsLower(prev) && char.IsUpper(curr));
    }
}
