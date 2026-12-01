var path = args.Length > 0 ? args[0] : "input";
if (!File.Exists(path))
{
    Console.Error.WriteLine($"Input file not found: {path}");
    return 1;
}

var input = File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd('\n');

Run("Part 1", Solution.Part1);
Run("Part 2", Solution.Part2);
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
