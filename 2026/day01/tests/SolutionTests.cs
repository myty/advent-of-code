namespace AdventOfCode;

public class Day01Tests
{
  // Paste the puzzle example into tests/test-input and set the expected answers.
  private const string Part1Expected = "186276";
  private const string Part2Expected = "193050";

  private static string TestInput =>
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "day01", "tests", "test-input"))
      .ReplaceLineEndings("\n")
      .TrimEnd('\n');

  [Fact]
  public void Part1()
  {
    Assert.Equal(Part1Expected, Day01.Part1(TestInput));
  }

  [Fact]
  public void Part2()
  {
    Assert.Equal(Part2Expected, Day01.Part2(TestInput));
  }
}
