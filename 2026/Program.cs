if (args.Length is < 1 or > 2 || !int.TryParse(args[0], out int day) || day is < 1 or > 25)
{
  Console.Error.WriteLine("Usage: dotnet run -- DAY [INPUT]");
  return 1;
}

var solution = Assembly.GetExecutingAssembly().GetType($"AdventOfCode.Day{day:00}");
var part1 = solution?.GetMethod("Part1")?.CreateDelegate<Func<string, string>>();
var part2 = solution?.GetMethod("Part2")?.CreateDelegate<Func<string, string>>();
if (part1 is null || part2 is null)
{
  Console.Error.WriteLine($"Solution not found for day {day:00}.");
  return 1;
}

var path = args.Length > 1 ? args[1] : "input";
if (!File.Exists(path))
{
  Console.Error.WriteLine($"Input file not found: {path}");
  return 1;
}

var input = File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n');

Run("Part 1", part1);
Run("Part 2", part2);
return 0;

void Run(string name, Func<string, string> part)
{
  try
  {
    Console.WriteLine($"{name}: {part(input)}");
  }
  catch (NotImplementedException)
  {
    Console.WriteLine($"{name}: not implemented");
  }
}
