#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
action="${1:-}"
day="${2:-}"

if [[ ! "$day" =~ ^[0-9]{1,2}$ ]] || (( 10#$day < 1 || 10#$day > 25 )); then
  echo "Provide a day number from 1 to 25." >&2
  exit 1
fi

day=$((10#$day))
printf -v day_dir '%s/day%02d' "$root" "$day"
printf -v day_name 'Day%02d' "$day"
printf -v day_folder 'day%02d' "$day"

if [[ "$action" == submit ]]; then
  if [[ $# -ne 4 || ( "$3" != 1 && "$3" != 2 ) || -z "$4" ]]; then
    echo "Usage: mise run submit DAY PART ANSWER (PART is 1 or 2)." >&2
    exit 1
  fi
  exec aoc submit --year 2026 --day "$day" "$3" "$4"
fi

if [[ $# -ne 2 ]]; then
  echo "Usage: mise run $action DAY" >&2
  exit 1
fi

if [[ "$action" == download && ! -e "$day_dir" ]]; then
  mkdir "$day_dir"
  (cd "$root/dayTemplate" && tar --exclude=bin --exclude=obj -cf - .) |
    (cd "$day_dir" && tar -xf -)
  sed "s/DayTemplate/$day_name/g; s/dayTemplate/$day_folder/g" "$root/dayTemplate/Solution.cs" > "$day_dir/Solution.cs"
  sed "s/DayTemplate/$day_name/g; s/dayTemplate/$day_folder/g" "$root/dayTemplate/tests/SolutionTests.cs" > "$day_dir/tests/SolutionTests.cs"
fi

if [[ ! -d "$day_dir" ]]; then
  echo "Day directory does not exist: $day_dir" >&2
  exit 1
fi

cd "$day_dir"
case "$action" in
  download)
    if [[ ! -e input && ! -e puzzle.md ]]; then
      aoc download --year 2026 --day "$day"
    elif [[ ! -e input ]]; then
      aoc download --year 2026 --day "$day" --input-only
    elif [[ ! -e puzzle.md ]]; then
      aoc download --year 2026 --day "$day" --puzzle-only
    else
      echo "Input and puzzle.md already exist in $day_dir."
    fi
    ;;
  refresh)
    aoc download --year 2026 --day "$day" --puzzle-only --overwrite
    ;;
  run)
    dotnet run --project "$root/AdventOfCode.csproj" -- "$day"
    ;;
  test)
    dotnet test "$root/AdventOfCode.Tests.csproj" --filter "FullyQualifiedName~${day_name}"
    ;;
  format)
    csharpier format .
    ;;
  *)
    echo "Unknown action: $action" >&2
    exit 1
    ;;
esac
