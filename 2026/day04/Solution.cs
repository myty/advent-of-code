using System.Text;

namespace AdventOfCode;

public static class Day04
{
    public static string Part1(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var total = 0;

        foreach (var line in lines)
        {
            total += InstructionCount(line);
        }

        return $"{total}";
    }

    private static int InstructionCount(string line)
    {
        List<char> colorPool = [.. line.Where(c => c != '?').OrderDescending()];

        if (colorPool.Count == 0)
        {
            colorPool.Add('r');
        }

        int wildcardSize = line.Count(c => c == '?');
        int smallestSize = line.Length;
        string winningCombination = "";

        // Loop through the unknowns and try all combinations
        foreach (string combination in Generate(colorPool, wildcardSize))
        {
            var filledLine = FillLine(line, combination);

            Console.WriteLine(filledLine);

            var smallestPatternLength = FindSmallestPattern(filledLine).Length;
            if (smallestPatternLength == 1)
            {
                winningCombination = filledLine;
                return smallestPatternLength;
            }

            if (smallestPatternLength < smallestSize)
            {
                winningCombination = filledLine;
                smallestSize = smallestPatternLength;
            }
        }

        return smallestSize;
    }

    private static string FillLine(string line, string combination)
    {
        var filledLine = line.ToCharArray();

        for (int i = 0, p = 0; i < filledLine.Length; i++)
        {
            if (filledLine[i] != '?')
            {
                continue;
            }

            filledLine[i] = combination[p++];
        }

        return new string(filledLine);
    }

    public static IEnumerable<string> Generate(List<char> pool, int length, string current = "")
    {
        if (current.Length == length)
        {
            yield return current;
            yield break;
        }

        foreach (char c in pool)
        {
            foreach (var result in Generate(pool, length, current + c))
            {
                yield return result;
            }
        }
    }

    public static string FindSmallestPattern(string s)
    {
        for (int patternLength = 1; patternLength <= s.Length; patternLength++)
        {
            string pattern = s[..patternLength];

            var repeated = new StringBuilder();

            while (repeated.Length < s.Length)
            {
                repeated.Append(pattern);
            }

            if (repeated.ToString(0, s.Length) == s)
            {
                return pattern;
            }
        }

        return s;
    }

    public static string Part2(string input)
    {
        var line = input.ReplaceLineEndings("");
        var total = InstructionCount(line);

        return $"{total}";
    }
}
