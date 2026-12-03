# 2026

This year's puzzles use C# and .NET 11. The repository's
[Mise](https://mise.jdx.dev/) configuration provides the SDK,
[CSharpier](https://csharpier.com/), and
[aoc-cli](https://github.com/scarvalhojr/aoc-cli).

Configure aoc-cli with your Advent of Code session cookie as described in its
documentation. Keep the cookie out of the repository. The
`ADVENT_OF_CODE_SESSION` environment variable takes precedence over the default
session file; update it if the existing cookie expires.

## Daily workflow

Run these commands from `2026`, replacing `1` with the day:

```sh
mise install dotnet dotnet:csharpier cargo:aoc-cli
mise run download 1
mise run test 1
mise run run 1
mise run format 1
mise run submit 1 1 ANSWER
mise run refresh 1
```

`download` creates `day01` from `dayTemplate` if it does not exist, then
downloads `input` and `puzzle.md`. It preserves existing files and retries only
missing downloads. Add your solution to the day's `Solution.cs` and its xUnit
tests to the day's `tests` directory. All days share one executable and one
test project; the daily commands select the requested day.

Each day uses a uniquely named class in the `AdventOfCode` namespace, such as
`Day01`, and a corresponding `Day01Tests` class. Prefix additional test class
names with the day name so the daily test command selects them. The SDK's
implicit global usings apply to both projects, and the test project also
globally imports xUnit. Test classes group each day's tests; fixtures or
collections can be added if shared setup or execution control becomes necessary.

`submit` takes the day, part (1 or 2), and your explicit answer. `refresh`
overwrites only `puzzle.md`, so use it after unlocking part two.

## Commit formatting

Install the repository's pre-commit hook once from the repository root:

```sh
mise install hk
mise exec -- hk install --mise
```

The hook formats staged 2026 C# files with CSharpier and preserves unstaged
changes. Install the 2026 Mise tools above before committing.
