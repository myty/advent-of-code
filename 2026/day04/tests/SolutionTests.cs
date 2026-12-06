namespace AdventOfCode;

public class Day04Tests
{
    // Paste the puzzle example into tests/test-input and set the expected answers.
    private const string Part1Expected = "16";
    private const string Part2Expected = "16";

    private static string TestInput01 =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "day04", "tests", "test-input"))
            .ReplaceLineEndings("\n")
            .TrimEnd('\n');

    private static string TestInput02 =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "day04", "tests", "test-input-2"))
            .ReplaceLineEndings("\n")
            .TrimEnd('\n');

    [Fact]
    public void Part1()
    {
        Assert.Equal(Part1Expected, Day04.Part1(TestInput01));
    }

    [Fact(Skip = "Not solved")]
    public void Part2()
    {
        Assert.Equal(Part2Expected, Day04.Part2(TestInput02));
    }
}
