namespace AdventOfCode;

public static class Day01
{
  public static string Part1(string input)
  {
    Dictionary<string, int> idCounts = [];

    foreach (string? line in input.Split(Environment.NewLine))
    {
      if (line is null || line.IsWhiteSpace())
      {
        continue;
      }

      idCounts[line] = idCounts.TryGetValue(line, out int value) ? ++value : 1;
    }

    int total = 1;

    foreach (var kvp in idCounts.ToList().OrderByDescending(a => a.Value).Take(3))
    {
      total = int.TryParse(kvp.Key, out int id) ? total * id : total;
    }

    return $"{total}";
  }

  public static string Part2(string input)
  {
    Dictionary<string, int> idCounts = [];

    foreach (string? line in input.Split(Environment.NewLine))
    {
      if (line is null || line.IsWhiteSpace())
      {
        continue;
      }

      idCounts[line] = idCounts.TryGetValue(line, out int value) ? ++value : 1;
    }

    int total = 1;

    foreach (var kvp in idCounts.ToList().OrderBy(a => a.Value).Take(3))
    {
      total = int.TryParse(kvp.Key, out int id) ? total * id : total;
    }

    return $"{total}";
  }
}
