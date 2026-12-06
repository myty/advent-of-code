namespace AdventOfCode;

public class Day03Tests
{
    // Paste the puzzle example into tests/test-input and set the expected answers.
    private const string Part1Expected = "5";
    private const string Part2Expected = "TODO";

    private static string TestInput =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "day03", "tests", "test-input"))
            .ReplaceLineEndings("\n")
            .TrimEnd('\n');

    [Fact]
    public void Part1()
    {
        Assert.Equal(Part1Expected, Day03.Part1(TestInput));
    }

    [Fact(Skip = "Not solved")]
    public void Part2()
    {
        Assert.Equal(Part2Expected, Day03.Part2(TestInput));
    }
}
