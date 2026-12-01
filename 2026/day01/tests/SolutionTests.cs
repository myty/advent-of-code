using Xunit;

public class SolutionTests
{
    // Paste the puzzle example into tests/test-input and set the expected answers.
    private const string Part1Expected = "186276";
    private const string Part2Expected = "193050";

    private static string TestInput =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "test-input"))
            .ReplaceLineEndings("\n")
            .TrimEnd('\n');

    [Fact]
    public void Part1()
    {
        Assert.Equal(Part1Expected, Solution.Part1(TestInput));
    }

    [Fact]
    public void Part2()
    {
        Assert.Equal(Part2Expected, Solution.Part2(TestInput));
    }
}
