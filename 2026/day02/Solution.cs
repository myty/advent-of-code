namespace AdventOfCode;

public static class Day02
{
    private const string ROYGBV = "roygbv";
    private readonly static Dictionary<char, int> charMap = [];

    private static Dictionary<char, int> CharMap
    {
        get
        {
            if (charMap.Count > 0)
            {
                return charMap;
            }

            for (int i = 1; i <= ROYGBV.Length; i++)
            {
                char c = ROYGBV[i - 1];
                charMap.Add(c, i);
            }

            return charMap;
        }
    }

    //obbvb
    public static string Part1(string input)
    {
        return Calculate(input);
    }

    public static string Part2(string input)
    {
        string sortedInput = SortInput(input);

        return Calculate(sortedInput);
    }

    private static string Calculate(string input)
    {
        int total = 0;
        int currPos = 1;

        foreach (char c in input)
        {
            var nextPos = CharMap[c];

            if (nextPos == currPos)
            {
                total += ROYGBV.Length;
                continue;
            }

            if (nextPos > currPos)
            {
                total += nextPos - currPos;
            }
            else
            {
                total += ROYGBV.Length - (currPos - nextPos);
            }

            currPos = nextPos;
        }

        return $"{total}";
    }

    private static string SortInput(string input)
    {
        char[] inputArray = input.ToCharArray();
        var sortedInput = string.Concat(inputArray
            .Select((c) => {
                var position = CharMap[c];

                return new
                {
                    Position = position == 1 ? ROYGBV.Length + 1 : position,
                    Char = c
                };
            })
            .OrderByDescending(i => i.Position)
            .Select(i => i.Char)
        );

        return sortedInput;
    }
}
