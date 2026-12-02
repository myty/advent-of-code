namespace AdventOfCode;

public class DayTemplateTests
{
  // Paste the puzzle example into tests/test-input and set the expected answers.
  private const string Part1Expected = "TODO";
  private const string Part2Expected = "TODO";

  private static string TestInput =>
    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "dayTemplate", "tests", "test-input"))
      .ReplaceLineEndings("\n")
      .TrimEnd('\n');

  [Fact]
  public void Part1()
  {
    Assert.Equal(Part1Expected, DayTemplate.Part1(TestInput));
  }

  [Fact]
  public void Part2()
  {
    Assert.Equal(Part2Expected, DayTemplate.Part2(TestInput));
  }
}
