namespace AdventOfCode;

public class Day02Tests
{
  // Paste the puzzle example into tests/test-input and set the expected answers.
  private const string Part1Expected = "16";
  private const string Part2Expected = "32";

  private static string TestInput =>
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "day02", "tests", "test-input"))
      .ReplaceLineEndings("\n")
      .TrimEnd('\n');

  [Fact]
  public void Part1()
  {
    Assert.Equal(Part1Expected, Day02.Part1(TestInput));
  }

  [Fact]
  public void Part2()
  {
    Assert.Equal(Part2Expected, Day02.Part2("rybryb"));
  }
}
